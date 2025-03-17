####  build tar balls from latest docker images #####
az acr login --name mctoffline

docker export mctoffline.azurecr.io/mct.iis:latest > mct.iis.tar
docker export mctoffline.azurecr.io/mct.db:latest > mct.db.tar
docker export mctoffline.azurecr.io/mct.blob:1.0 > mct.blob.tar