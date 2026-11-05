-- Henter land og valuta fra Visma Business, til kodemapping\land.csv og kodemapping\valuta.csv i Konverteringsfabrikken.
--
-- Slik gjør du:
--   1. Åpne SQL Server Management Studio og velg Visma Business-firmadatabasen (f.eks. F0001) i nedtrekkslisten øverst.
--   2. Kjør skriptet (F5). Du får to resultater: land (Ctry) og valuta (Cur).
--   3. Høyreklikk i hvert resultat, velg «Save Results As…» og lagre som CSV i mappen
--      C:\Exsitec\Konverteringsfabrikken\Claude outputs\  med navnene  vb_land.csv  og  vb_valuta.csv
--   4. Si fra til Claude, som da oppdaterer land.csv og valuta.csv.
--
-- Skriptet leser bare. Alle kolonnene tas med (SELECT *), fordi navnet på ISO-kolonnen kan variere mellom versjoner.

SELECT * FROM dbo.Ctry ORDER BY 1;
SELECT * FROM dbo.Cur ORDER BY 1;
