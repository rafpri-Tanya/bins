from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI(title='BinStoreScanner.MlServicePython')
class Req(BaseModel):
    image_path: str

@app.post('/barcode')
def barcode(req: Req): return {'barcode': None}

@app.post('/ocr')
def ocr(req: Req): return {'text': req.image_path.split('/')[-1]}

@app.post('/embed')
def embed(req: Req): return {'vector':[0.1,0.2,0.3,0.4]}
