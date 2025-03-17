(
    echo -e "\n\n ------$(date) Starting Nginx Operations------\n\n"
    timeout 10m /bin/bash /root/CertificateSetup.sh
    nginx
    sleep 10
    if [ -n $CERT_KEY_PASSWORD ]
    then
	    rm -rf /server/password.txt
    fi
) 2>&1 | tee -a /server/nginx_startup.log