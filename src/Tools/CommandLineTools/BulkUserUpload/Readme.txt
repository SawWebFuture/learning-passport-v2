splitter python script validates a bulk user csv file and splits into multiple csv files

Use PyInstaller to create a single .exe file 

https://pypi.org/project/PyInstaller/
License: GNU General Public License v2 (GPLv2) (GPL license with a special exception which allows to use PyInstaller to build and distribute non-free programs (including commercial ones))

Get pyinstaller using 'pip install pyinstaller'

pyinstaller.exe splitter.py --onefile

For basic sanity :: (only checks extra values in a line)
splitter.exe mslearningmlx.csv 200 (number of lines per file)
For detailed sanity :: (checks for mandatory values and possible values for drop down)
splitter.exe mslearningmlx.csv 200 https://mslearningmlx.cloudapp.net jwttoken