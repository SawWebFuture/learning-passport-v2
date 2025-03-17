package net.azurefd.devsangam.twa;

import android.app.Activity;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.content.pm.ResolveInfo;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.widget.Toast;

import androidx.core.content.FileProvider;

import java.io.File;
import java.util.List;

public class FileViewActivity extends Activity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        Uri data = getIntent().getData();
        if (data != null) {
            String contentType = data.getQueryParameter(Constants.CONTENT_TYPE_INTENT_QUERY_PARAM);
            String fileName = data.getQueryParameter(Constants.FILENAME_INTENT_QUERY_PARAM);

            // check if file exists already
            File file = new File(getExternalFilesDir(Environment.DIRECTORY_DOWNLOADS), fileName);
            if (file.exists()) {
                // get content provider url for the file
                Uri contentProviderFileUri = FileProvider.getUriForFile(this, BuildConfig.APPLICATION_ID + ".fileprovider", file);

                Intent fileOpenIntent = new Intent(Intent.ACTION_VIEW);
                fileOpenIntent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                fileOpenIntent.setDataAndType(contentProviderFileUri, contentType);

                // check if there is at least 1 installed app
                // to handle the intent
                PackageManager packageManager = getPackageManager();
                List<ResolveInfo> activities = packageManager.queryIntentActivities(fileOpenIntent, PackageManager.MATCH_DEFAULT_ONLY);
                if (!activities.isEmpty()) {
                    startActivity(Intent.createChooser(fileOpenIntent, "View lesson"));
                }
                else {
                    Toast.makeText(this, "No apps installed to open this file", Toast.LENGTH_LONG).show();
                }
            }
            else {
                Toast.makeText(this, "The file could not be found. Please download and try again", Toast.LENGTH_LONG).show();
            }

            finish();
        }
    }
}
