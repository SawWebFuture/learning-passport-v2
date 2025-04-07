#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Using Ubuntu 22.04 as base OS. Can be changed later.
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy
WORKDIR /published
EXPOSE 8080 443
ENV KeyVaultIntegrated="false"
ENV HubDevice="true"
ENV idpSelection="6"
ENV Features__CommentDisabled="true"
ENV BrowserAppInsightsDisabled="true"

RUN apt-get update && apt-get install -y apt-utils
RUN apt-get install -y fonts-dejavu-core=2.37-2build1
RUN apt-get install -y fontconfig-config=2.13.1-4.2ubuntu5 
RUN apt-get install -y libfontconfig1=2.13.1-4.2ubuntu5
RUN apt-get install -y libx11-dev=2:1.7.5-1ubuntu0.3
RUN apt-get install -y libc6=2.35-0ubuntu3 --allow-downgrades
RUN apt-get install -y libc-dev-bin=2.35-0ubuntu3
RUN apt-get install -y libc6-dev=2.35-0ubuntu3
RUN apt-get install -y libgdiplus=6.0.4+dfsg-2
RUN apt-get install -y libcairo2=1.16.0-5ubuntu2 

# Pakcages for IronPDF
RUN apt-get install -y libgtk2.0-0=2.24.33-2ubuntu2
RUN apt-get install -y libnss3=2:3.98-0ubuntu0.22.04.2
RUN apt-get install -y libatk-bridge2.0-0=2.38.0-3
RUN apt-get install -y libx11-xcb1=2:1.7.5-1ubuntu0.3
RUN apt-get install -y libxcb-dri3-0=1.14-3ubuntu3
RUN apt-get install -y libdrm-common=2.4.110-1ubuntu1
RUN apt-get install -y libxrender1=1:0.9.10-1build4
RUN apt-get install -y libxshmfence1=1.3-1build4
RUN apt-get install -y libasound2=1.2.6.1-1ubuntu1
RUN apt-get install -y libgbm1=22.0.1-1ubuntu2
RUN apt-get install -y libappindicator3-1=12.10.1+20.10.20200706.1-0ubuntu1

COPY ["IoT/", "."]

# update write permissions
RUN chmod +rwx /published/IronCefSubprocess

ENTRYPOINT ["dotnet", "MlxLearningWebSite.dll"]