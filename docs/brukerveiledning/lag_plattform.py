"""Lager dokumentet «Språk og plattform.pdf» i programmappen: teknisk løsning, kompilering, krav til server,
fordeler og ulemper. Samme utseende som brukerveiledningen. Bare på norsk. Innholdet ligger i innhold_plattform.py.

    python docs\\brukerveiledning\\lag_plattform.py"""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lag_veiledning import bygg, ROT

if __name__ == '__main__':
    bygg('no', sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROT, 'Språk og plattform.pdf'), 'innhold_plattform')
