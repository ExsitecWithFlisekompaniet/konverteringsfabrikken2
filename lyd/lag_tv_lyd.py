"""Lager lyd/tv_lyd.wav: en kort lydsnutt i stil med et gammelt TV-apparat (nettbrum, sus og knitring) som kan spilles i sløyfe.
Lyden er laget fra bunnen av med matematikk og tilfeldige tall, så den er fri å bruke og kan ligge i repoet.
    python lyd/lag_tv_lyd.py
Krever numpy. Samme frø gir samme fil."""
import os, wave
import numpy as np

HER = os.path.dirname(os.path.abspath(__file__))
RATE = 22050
SEK = 6.0                     # hele perioder av 50 Hz og 15 625 Hz-tonen, så sløyfen ikke klikker
n = int(RATE * SEK)
t = np.arange(n) / RATE
rng = np.random.default_rng(1960)

# Nettbrum 50 Hz med overtoner, som en gammel TV med rørforsterker
brum = 0.10 * np.sin(2 * np.pi * 50 * t) + 0.05 * np.sin(2 * np.pi * 100 * t) + 0.03 * np.sin(2 * np.pi * 150 * t)
brum *= 1 + 0.15 * np.sin(2 * np.pi * (1 / SEK) * 3 * t)          # svak pulsering, tre ganger per sløyfe

# Sus (hvit støy, litt lavpassfiltrert), varierer rolig i styrke
sus = rng.normal(0, 1, n)
k = np.ones(4) / 4
sus = np.convolve(sus, k, mode='same')
sus *= 0.035 * (1 + 0.5 * np.sin(2 * np.pi * (2 / SEK) * t + 1.0))

# Den høye linjefrekvenstonen fra billedrøret (15 625 Hz) ligger over Nyquist her; bruk en svak 7 812 Hz-overtone i stedet
pip = 0.006 * np.sin(2 * np.pi * 7812.5 * t)

# Knitring: korte smell med tilfeldig avstand og styrke
knitr = np.zeros(n)
pos = 0
while True:
    pos += int(rng.exponential(RATE * 0.25))
    if pos >= n - 200: break
    lengde = rng.integers(20, 120)
    styrke = rng.uniform(0.05, 0.35) * rng.choice([-1, 1])
    knitr[pos:pos + lengde] += styrke * np.exp(-np.arange(lengde) / (lengde / 4)) * rng.normal(0, 1, lengde)

lyd = brum + sus + pip + knitr

# Sømløs sløyfe: de siste 0,3 sekundene tones over i de første
x = int(RATE * 0.3)
inn = np.linspace(0, 1, x)
lyd[:x] = lyd[:x] * inn + lyd[-x:] * (1 - inn)
lyd = lyd[:-x]

lyd = lyd / np.max(np.abs(lyd)) * 0.45                              # dempet, så den ikke blir plagsom
data = (lyd * 32767).astype('<i2').tobytes()
with wave.open(os.path.join(HER, 'tv_lyd.wav'), 'wb') as w:
    w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(data)
print('ok', len(data) // 2 / RATE, 'sekunder')
