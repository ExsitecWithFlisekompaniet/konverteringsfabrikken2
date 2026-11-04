/* =====================================================================================================
   Kopier tabellen dbo.R4 fra databasen F0100 til databasen F0402 – struktur og data
   -----------------------------------------------------------------------------------------------------
   Kjøres i SQL Server Management Studio på instansen der begge databasene ligger (F5).

   Slik virker skriptet:
     A) Finnes ikke R4 i F0402, lages tabellen med hele strukturen fra F0100:
        kolonner (type, lengde, NULL/NOT NULL, collation, identity, beregnede kolonner),
        standardverdier, primærnøkkel, unike nøkler, indekser (med INCLUDE og filter),
        CHECK-regler og triggere. Deretter kopieres alle radene.
     B) Finnes R4 allerede i F0402 (vanlig i Visma Business, der alle firmadatabaser har
        de samme tabellene), beholdes strukturen der, og radene kopieres til kolonnene som
        heter det samme i begge. Skriptet stopper hvis tabellen i F0402 har rader, med mindre
        @TomMaalForst = 1.  Med @GjenskapTabell = 1 slettes tabellen i F0402 og lages på nytt
        som i A.

   Alt kjøres i én transaksjon: går noe galt, rulles alt tilbake og F0402 er som før.
   Fremmednøkler kopieres ikke (Visma Business bruker dem ikke).

   TA BACKUP AV F0402 FØRST. Kjør gjerne med @KunVis = 1 først for å se SQL-en som blir kjørt.
   ===================================================================================================== */

USE [F0100];
SET NOCOUNT ON;

DECLARE @Skjema         sysname = N'dbo';
DECLARE @Tabell         sysname = N'R4';
DECLARE @MaalDb         sysname = N'F0402';
DECLARE @KunVis         bit     = 0;   -- 1 = bare skriv ut SQL-en, endrer ingenting
DECLARE @TomMaalForst   bit     = 0;   -- 1 = slett radene som ligger i F0402.dbo.R4 før kopieringen (variant B)
DECLARE @GjenskapTabell bit     = 0;   -- 1 = slett F0402.dbo.R4 og lag den på nytt med strukturen fra F0100

-- ------------------------------------------------------------------ kontroller
DECLARE @Kilde   nvarchar(400) = QUOTENAME(@Skjema) + N'.' + QUOTENAME(@Tabell);
DECLARE @KildeFull nvarchar(600) = QUOTENAME(DB_NAME()) + N'.' + @Kilde;
DECLARE @MaalFull  nvarchar(600) = QUOTENAME(@MaalDb) + N'.' + @Kilde;
DECLARE @ObjId   int = OBJECT_ID(@Kilde, N'U');
DECLARE @Kjor    nvarchar(800) = QUOTENAME(@MaalDb) + N'.sys.sp_executesql';
DECLARE @CRLF    nchar(2) = NCHAR(13) + NCHAR(10);

IF @ObjId IS NULL
BEGIN
    RAISERROR(N'Finner ikke tabellen %s i databasen %s.', 16, 1, @Kilde, N'F0100');
    RETURN;
END;
IF DB_ID(@MaalDb) IS NULL
BEGIN
    RAISERROR(N'Finner ikke databasen %s.', 16, 1, @MaalDb);
    RETURN;
END;

DECLARE @MaalFinnes bit = CASE WHEN OBJECT_ID(@MaalFull, N'U') IS NULL THEN 0 ELSE 1 END;
DECLARE @LagStruktur bit = CASE WHEN @MaalFinnes = 0 OR @GjenskapTabell = 1 THEN 1 ELSE 0 END;
DECLARE @AntallKilde bigint, @AntallMaal bigint = 0, @s nvarchar(max);

SET @s = N'SELECT @n = COUNT_BIG(*) FROM ' + @KildeFull + N';';
EXEC sp_executesql @s, N'@n bigint OUTPUT', @n = @AntallKilde OUTPUT;

IF @MaalFinnes = 1
BEGIN
    SET @s = N'SELECT @n = COUNT_BIG(*) FROM ' + @MaalFull + N';';
    EXEC sp_executesql @s, N'@n bigint OUTPUT', @n = @AntallMaal OUTPUT;
END;

PRINT N'Kilde: ' + @KildeFull + N', ' + CAST(@AntallKilde AS nvarchar(20)) + N' rader.';
PRINT N'Mål:   ' + @MaalFull + CASE WHEN @MaalFinnes = 1 THEN N' finnes, ' + CAST(@AntallMaal AS nvarchar(20)) + N' rader.' ELSE N' finnes ikke og lages.' END;

IF @MaalFinnes = 1 AND @LagStruktur = 0 AND @AntallMaal > 0 AND @TomMaalForst = 0
BEGIN
    RAISERROR(N'%s har allerede rader. Sett @TomMaalForst = 1 for å slette dem før kopieringen, eller @GjenskapTabell = 1 for å lage tabellen på nytt.', 16, 1, @MaalFull);
    RETURN;
END;

-- ------------------------------------------------------------------ bygg opp stegene
-- Fase: 1 slett/tøm, 2 lag tabell, 3 klynget indeks/primærnøkkel, 4 data, 5 andre indekser, 6 CHECK, 7 triggere
CREATE TABLE #Steg (Nr int IDENTITY(1,1), Fase int, Beskrivelse nvarchar(400), Sql nvarchar(max));

IF @MaalFinnes = 1 AND @GjenskapTabell = 1
    INSERT #Steg (Fase, Beskrivelse, Sql) VALUES (1, N'Slett tabellen i målet', N'DROP TABLE ' + @Kilde + N';');
ELSE IF @MaalFinnes = 1 AND @TomMaalForst = 1
    INSERT #Steg (Fase, Beskrivelse, Sql) VALUES (1, N'Slett radene i målet', N'DELETE FROM ' + @Kilde + N';');

-- Kolonnene i kilden, med fullstendig definisjon
SELECT  c.column_id,
        c.name,
        c.is_computed,
        Innsettbar = CASE WHEN c.is_computed = 1 OR c.system_type_id = 189 THEN 0 ELSE 1 END,   -- 189 = timestamp/rowversion
        ErIdentity = c.is_identity,
        Definisjon = QUOTENAME(c.name) + N' ' +
            CASE WHEN c.is_computed = 1
                 THEN N'AS ' + cc.definition + CASE WHEN cc.is_persisted = 1 THEN N' PERSISTED' ELSE N'' END
                 ELSE
                    QUOTENAME(t.name) +
                    CASE
                        WHEN t.name IN (N'varchar', N'char', N'varbinary', N'binary')
                            THEN N'(' + CASE WHEN c.max_length = -1 THEN N'max' ELSE CAST(c.max_length AS nvarchar(10)) END + N')'
                        WHEN t.name IN (N'nvarchar', N'nchar')
                            THEN N'(' + CASE WHEN c.max_length = -1 THEN N'max' ELSE CAST(c.max_length / 2 AS nvarchar(10)) END + N')'
                        WHEN t.name IN (N'decimal', N'numeric')
                            THEN N'(' + CAST(c.precision AS nvarchar(10)) + N',' + CAST(c.scale AS nvarchar(10)) + N')'
                        WHEN t.name IN (N'datetime2', N'time', N'datetimeoffset')
                            THEN N'(' + CAST(c.scale AS nvarchar(10)) + N')'
                        WHEN t.name = N'float'
                            THEN N'(' + CAST(c.precision AS nvarchar(10)) + N')'
                        ELSE N''
                    END +
                    CASE WHEN c.collation_name IS NOT NULL THEN N' COLLATE ' + c.collation_name ELSE N'' END +
                    CASE WHEN ic.column_id IS NOT NULL
                         THEN N' IDENTITY(' + CAST(ic.seed_value AS nvarchar(40)) + N',' + CAST(ic.increment_value AS nvarchar(40)) + N')'
                         ELSE N'' END +
                    CASE WHEN c.is_nullable = 1 THEN N' NULL' ELSE N' NOT NULL' END +
                    CASE WHEN dc.object_id IS NOT NULL
                         THEN CASE WHEN dc.is_system_named = 1 THEN N'' ELSE N' CONSTRAINT ' + QUOTENAME(dc.name) END + N' DEFAULT ' + dc.definition
                         ELSE N'' END
            END
INTO    #Kol
FROM    sys.columns c
JOIN    sys.types t ON t.user_type_id = CASE WHEN c.system_type_id = 240 THEN c.user_type_id ELSE c.system_type_id END   -- grunntypen, ikke alias
LEFT JOIN sys.computed_columns cc   ON cc.object_id = c.object_id AND cc.column_id = c.column_id
LEFT JOIN sys.identity_columns ic   ON ic.object_id = c.object_id AND ic.column_id = c.column_id
LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
WHERE   c.object_id = @ObjId;

-- Kolonnene som kopieres: i variant B bare de som finnes og kan settes inn i målet
CREATE TABLE #MaalKol (name sysname, Innsettbar bit, ErIdentity bit);
IF @LagStruktur = 0
BEGIN
    SET @s = N'INSERT #MaalKol (name, Innsettbar, ErIdentity)
               SELECT name, CASE WHEN is_computed = 1 OR system_type_id = 189 THEN 0 ELSE 1 END, is_identity
               FROM ' + QUOTENAME(@MaalDb) + N'.sys.columns
               WHERE object_id = OBJECT_ID(@m, N''U'');';
    EXEC sp_executesql @s, N'@m nvarchar(600)', @m = @MaalFull;
END;

DECLARE @Kolonneliste nvarchar(max), @Identity bit = 0;
IF @LagStruktur = 1
BEGIN
    SELECT @Kolonneliste = STUFF((SELECT N', ' + QUOTENAME(name) FROM #Kol WHERE Innsettbar = 1 ORDER BY column_id
                                  FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'');
    IF EXISTS (SELECT 1 FROM #Kol WHERE ErIdentity = 1) SET @Identity = 1;
END
ELSE
BEGIN
    SELECT @Kolonneliste = STUFF((SELECT N', ' + QUOTENAME(k.name)
                                  FROM #Kol k JOIN #MaalKol m ON m.name = k.name
                                  WHERE k.Innsettbar = 1 AND m.Innsettbar = 1 ORDER BY k.column_id
                                  FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'');
    IF EXISTS (SELECT 1 FROM #Kol k JOIN #MaalKol m ON m.name = k.name WHERE m.ErIdentity = 1 AND k.Innsettbar = 1) SET @Identity = 1;

    DECLARE @Mangler nvarchar(max);
    SELECT @Mangler = STUFF((SELECT N', ' + k.name FROM #Kol k WHERE k.Innsettbar = 1 AND NOT EXISTS (SELECT 1 FROM #MaalKol m WHERE m.name = k.name)
                             ORDER BY k.column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'');
    IF @Mangler IS NOT NULL PRINT N'Merk: disse kolonnene finnes i F0100, men ikke i F0402, og blir ikke kopiert: ' + @Mangler;
    SELECT @Mangler = STUFF((SELECT N', ' + m.name FROM #MaalKol m WHERE m.Innsettbar = 1 AND NOT EXISTS (SELECT 1 FROM #Kol k WHERE k.name = m.name)
                             FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'');
    IF @Mangler IS NOT NULL PRINT N'Merk: disse kolonnene finnes bare i F0402 og får standardverdien der: ' + @Mangler;
END;

IF @Kolonneliste IS NULL
BEGIN
    RAISERROR(N'Ingen kolonner å kopiere.', 16, 1);
    RETURN;
END;

-- Struktur (variant A, eller B med @GjenskapTabell = 1)
IF @LagStruktur = 1
BEGIN
    INSERT #Steg (Fase, Beskrivelse, Sql)
    SELECT 2, N'Lag tabellen',
           N'CREATE TABLE ' + @Kilde + N'(' + @CRLF +
           STUFF((SELECT N',' + @CRLF + N'    ' + Definisjon FROM #Kol ORDER BY column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 3, N'') +
           @CRLF + N');';

    -- Primærnøkkel, unike nøkler og indekser
    INSERT #Steg (Fase, Beskrivelse, Sql)
    SELECT  CASE WHEN i.type = 1 THEN 3 ELSE 5 END,
            CASE WHEN i.is_primary_key = 1 THEN N'Primærnøkkel ' WHEN i.is_unique_constraint = 1 THEN N'Unik nøkkel ' ELSE N'Indeks ' END + i.name,
            CASE
                WHEN i.is_primary_key = 1 OR i.is_unique_constraint = 1 THEN
                    N'ALTER TABLE ' + @Kilde + N' ADD CONSTRAINT ' + QUOTENAME(i.name) +
                    CASE WHEN i.is_primary_key = 1 THEN N' PRIMARY KEY ' ELSE N' UNIQUE ' END +
                    CASE WHEN i.type = 1 THEN N'CLUSTERED' ELSE N'NONCLUSTERED' END + N' (' + n.Nokler + N')'
                ELSE
                    N'CREATE ' + CASE WHEN i.is_unique = 1 THEN N'UNIQUE ' ELSE N'' END +
                    CASE WHEN i.type = 1 THEN N'CLUSTERED' ELSE N'NONCLUSTERED' END +
                    N' INDEX ' + QUOTENAME(i.name) + N' ON ' + @Kilde + N' (' + n.Nokler + N')' +
                    CASE WHEN n.Inkludert IS NOT NULL THEN N' INCLUDE (' + n.Inkludert + N')' ELSE N'' END +
                    CASE WHEN i.has_filter = 1 THEN N' WHERE ' + i.filter_definition ELSE N'' END
            END +
            CASE WHEN i.ignore_dup_key = 1 OR i.fill_factor > 0
                 THEN N' WITH (' +
                      CASE WHEN i.ignore_dup_key = 1 THEN N'IGNORE_DUP_KEY = ON' ELSE N'' END +
                      CASE WHEN i.ignore_dup_key = 1 AND i.fill_factor > 0 THEN N', ' ELSE N'' END +
                      CASE WHEN i.fill_factor > 0 THEN N'FILLFACTOR = ' + CAST(i.fill_factor AS nvarchar(5)) ELSE N'' END + N')'
                 ELSE N'' END + N';'
    FROM    sys.indexes i
    CROSS APPLY (SELECT
                Nokler = STUFF((SELECT N', ' + QUOTENAME(c.name) + CASE WHEN ic.is_descending_key = 1 THEN N' DESC' ELSE N' ASC' END
                                FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                                WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 0 AND ic.key_ordinal > 0
                                ORDER BY ic.key_ordinal FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''),
                Inkludert = STUFF((SELECT N', ' + QUOTENAME(c.name)
                                   FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                                   WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 1
                                   ORDER BY ic.index_column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'')
            ) n
    WHERE   i.object_id = @ObjId AND i.type IN (1, 2) AND i.is_hypothetical = 0;

    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = @ObjId AND type NOT IN (0, 1, 2))
        PRINT N'Merk: tabellen har indekser av en annen type (f.eks. columnstore eller XML). De kopieres ikke.';

    -- CHECK-regler
    INSERT #Steg (Fase, Beskrivelse, Sql)
    SELECT 6, N'CHECK ' + cc.name,
           N'ALTER TABLE ' + @Kilde + N' WITH ' + CASE WHEN cc.is_not_trusted = 1 THEN N'NOCHECK' ELSE N'CHECK' END +
           N' ADD CONSTRAINT ' + QUOTENAME(cc.name) + N' CHECK ' + cc.definition + N';' +
           CASE WHEN cc.is_disabled = 1 THEN N' ALTER TABLE ' + @Kilde + N' NOCHECK CONSTRAINT ' + QUOTENAME(cc.name) + N';' ELSE N'' END
    FROM   sys.check_constraints cc
    WHERE  cc.parent_object_id = @ObjId;

    -- Triggere (lages etter dataene, så de ikke kjøres under kopieringen)
    INSERT #Steg (Fase, Beskrivelse, Sql)
    SELECT 7, N'Trigger ' + tr.name, OBJECT_DEFINITION(tr.object_id)
    FROM   sys.triggers tr
    WHERE  tr.parent_id = @ObjId AND OBJECT_DEFINITION(tr.object_id) IS NOT NULL;

    INSERT #Steg (Fase, Beskrivelse, Sql)
    SELECT 7, N'Slå av trigger ' + tr.name, N'DISABLE TRIGGER ' + QUOTENAME(tr.name) + N' ON ' + @Kilde + N';'
    FROM   sys.triggers tr
    WHERE  tr.parent_id = @ObjId AND tr.is_disabled = 1 AND OBJECT_DEFINITION(tr.object_id) IS NOT NULL;

    IF EXISTS (SELECT 1 FROM sys.triggers tr WHERE tr.parent_id = @ObjId AND OBJECT_DEFINITION(tr.object_id) IS NULL)
        PRINT N'Merk: tabellen har krypterte triggere. De kan ikke kopieres.';
END;

-- Dataene
INSERT #Steg (Fase, Beskrivelse, Sql)
VALUES (4, N'Kopier radene',
        CASE WHEN @Identity = 1 THEN N'SET IDENTITY_INSERT ' + @Kilde + N' ON;' + @CRLF ELSE N'' END +
        N'INSERT INTO ' + @Kilde + N' WITH (TABLOCK) (' + @Kolonneliste + N')' + @CRLF +
        N'SELECT ' + @Kolonneliste + @CRLF + N'FROM ' + @KildeFull + N';' +
        CASE WHEN @Identity = 1 THEN @CRLF + N'SET IDENTITY_INSERT ' + @Kilde + N' OFF;' ELSE N'' END);

-- ------------------------------------------------------------------ kjør
DECLARE @Nr int, @Beskr nvarchar(400), @Sql nvarchar(max), @i int;

BEGIN TRY
    IF @KunVis = 0 BEGIN TRANSACTION;

    DECLARE steg CURSOR LOCAL FAST_FORWARD FOR
        SELECT Nr, Beskrivelse, Sql FROM #Steg ORDER BY Fase, Nr;
    OPEN steg;
    FETCH NEXT FROM steg INTO @Nr, @Beskr, @Sql;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        PRINT N'-- ' + @Beskr;
        SET @i = 1;
        WHILE @i <= LEN(@Sql) BEGIN PRINT SUBSTRING(@Sql, @i, 4000); SET @i = @i + 4000; END;   -- PRINT viser maks 4000 tegn
        PRINT N'GO';
        IF @KunVis = 0 EXEC @Kjor @Sql;   -- kjøres i måldatabasen
        FETCH NEXT FROM steg INTO @Nr, @Beskr, @Sql;
    END;
    CLOSE steg; DEALLOCATE steg;

    IF @KunVis = 0
    BEGIN
        SET @s = N'SELECT @n = COUNT_BIG(*) FROM ' + @MaalFull + N';';
        EXEC sp_executesql @s, N'@n bigint OUTPUT', @n = @AntallMaal OUTPUT;
        IF @AntallMaal <> @AntallKilde
            RAISERROR(N'Antall rader stemmer ikke: %I64d i kilden, %I64d i målet. Alt rulles tilbake.', 16, 1, @AntallKilde, @AntallMaal);
        COMMIT TRANSACTION;
        PRINT N'';
        PRINT N'Ferdig: ' + CAST(@AntallMaal AS nvarchar(20)) + N' rader kopiert til ' + @MaalFull + N'.';
    END
    ELSE
        PRINT N'Bare vist (@KunVis = 1). Ingenting er endret.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    IF CURSOR_STATUS('local', 'steg') >= 0 BEGIN CLOSE steg; DEALLOCATE steg; END;
    DECLARE @Feil nvarchar(4000) = ERROR_MESSAGE();
    RAISERROR(N'Feilet, alt er rullet tilbake: %s', 16, 1, @Feil);
END CATCH;

DROP TABLE #Steg;
DROP TABLE #Kol;
DROP TABLE #MaalKol;
