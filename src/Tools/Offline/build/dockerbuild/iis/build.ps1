####  build iis container image from latest bits #####
az acr login --name mctoffline
docker rmi mctoffline.azurecr.io/mct.iis:latest 2>&1| Out-Null
docker build -t mctoffline.azurecr.io/mct.iis:latest .