FROM mcr.microsoft.com/mirror/docker/library/nginx:1.20

# RUN curl -sL https://aka.ms/InstallAzureCLIDeb | bash
RUN apt-get update && apt-get install -y jq=1.6-2.1 

COPY ["default.conf", "/etc/nginx/conf.d/default.conf"]
COPY ["CertificateSetup.sh", "/root/CertificateSetup.sh"]
COPY ["Entrypoint.sh","/root/Entrypoint.sh"]
COPY ["502.html", "/usr/share/nginx/html/502.html"]

EXPOSE 443

CMD ["/bin/bash","/root/Entrypoint.sh"]