#Download base image
FROM mctoffline.azurecr.io/mct.iis:1.0

#Copy sangam server code
RUN powershell -NoProfile -Command Remove-Item -Recurse C:/inetpub/wwwroot/*
ADD wwwroot C:/inetpub/wwwroot/

#Copy phone auth code
RUN powershell -NoProfile -Command Remove-Item -Recurse C:/inetpub/phoneauth/*
ADD phoneauth C:/inetpub/phoneauth/

#Add offline specific config files
ADD Web.config C:/inetpub/wwwroot/Web.config
ADD appsettings.json C:/inetpub/phoneauth/appsettings.json