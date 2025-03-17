package net.azurefd.devsangam.twa;

import android.app.Activity;
import android.app.DownloadManager;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.text.TextUtils;
import android.widget.Toast;

import androidx.core.content.FileProvider;

import java.io.File;

public class FileDownloadActivity extends Activity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        // get intent data that launched this activity
        // this is triggered from the web app by hitting the custom scheme URL
        Uri data = getIntent().getData();
        if (data != null) {
            String url = data.getQueryParameter(Constants.URL_INTENT_QUERY_PARAM);
            String fileName = data.getQueryParameter(Constants.FILENAME_INTENT_QUERY_PARAM);

            // check if file exists already
            File file = new File(getExternalFilesDir(Environment.DIRECTORY_DOWNLOADS), fileName);

            // download only if file is not already downloaded
            if (!file.exists()) {
                if (!TextUtils.isEmpty(url)) {
                    // enqueue download manager request
                    // this saves the file to the scoped storage of the application under the downloads folder
                    DownloadManager downloadManager = (DownloadManager) getSystemService(DOWNLOAD_SERVICE);
                    DownloadManager.Request fileDownloadRequest = new DownloadManager.Request(Uri.parse(url));

                    fileDownloadRequest.setAllowedNetworkTypes(DownloadManager.Request.NETWORK_WIFI | DownloadManager.Request.NETWORK_MOBILE)
                            .setNotificationVisibility(DownloadManager.Request.VISIBILITY_VISIBLE_NOTIFY_COMPLETED)
                            .setDestinationInExternalFilesDir(this, Environment.DIRECTORY_DOWNLOADS, fileName);

                    downloadManager.enqueue(fileDownloadRequest);
                }
            }
            else {
                Toast.makeText(this, "The file is already saved for offline.", Toast.LENGTH_LONG).show();
            }

            finish();
        }
    }
}
