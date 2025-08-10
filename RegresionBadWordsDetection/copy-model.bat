@echo off
REM Ruta origen del modelo entrenado
set source=C:\Users\hp\Documents\RegresionBadWordsDetection\RegresionBadWordsDetection\Model\modelo.zip

REM Ruta destino en la API
set destination=C:\Users\hp\Documents\RegresionBadWordsDetection\BadWordsAPI\Model\modelo.zip

REM Crear carpeta destino si no existe
if not exist "C:\Users\hp\Documents\RegresionBadWordsDetection\BadWordsAPI\Model" (
    mkdir "C:\Users\hp\Documents\RegresionBadWordsDetection\BadWordsAPI\Model"
)

REM Copiar el archivo
copy /Y "%source%" "%destination%"

echo Modelo copiado correctamente.
pause
