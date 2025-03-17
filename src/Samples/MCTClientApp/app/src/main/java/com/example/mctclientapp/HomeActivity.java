package com.example.mctclientapp;

import android.content.Intent;
import android.os.AsyncTask;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.widget.TextView;

import org.apache.http.HttpEntity;
import org.apache.http.HttpResponse;
import org.apache.http.NameValuePair;
import org.apache.http.client.HttpClient;
import org.apache.http.client.entity.UrlEncodedFormEntity;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.conn.scheme.Scheme;
import org.apache.http.conn.ssl.SSLSocketFactory;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.DefaultHttpClient;
import org.apache.http.message.BasicNameValuePair;
import org.json.JSONObject;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.util.ArrayList;
import java.util.List;

import androidx.appcompat.app.AppCompatActivity;


public class HomeActivity extends AppCompatActivity implements AsyncResponse {
    TextView responseText;
    TextView headerText;

    public int refreshTokenCount = 0;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_home);
        this.setTitle("Home");
        refreshTokenCount = 0;
        responseText = (TextView) findViewById(R.id.resopnseTextView);
        headerText = (TextView) findViewById(R.id.headerTextView);
        String accessToken = PreferenceManager.getDefaultSharedPreferences(this).getString(StringConstants.AccessTokenKey, StringConstants.DefaultValue);
        GetContentTask task = new GetContentTask();
        task.delegate = this;
       task.execute(accessToken);
    }

    @Override
    public void processFinish(String output)
    {
        headerText.setText("Your Profile:");
        responseText.setText(output);
    }

    @Override
    public void processError(String output)
    {
        headerText.setText("OOPS! Error:");
        responseText.setText(output);
    }

    @Override
    public void processRefreshToken() {
       if(refreshTokenCount == 0)
       {
           String accessToken = PreferenceManager.getDefaultSharedPreferences(this).getString(StringConstants.RefreshTokenKey, StringConstants.DefaultValue);
           RegreshTokenTask task = new RegreshTokenTask();
           task.delegate = this;
           task.execute(accessToken);
       }
       else {
           // need to show login page again.
           SighInActivity.SaveToken(this,null,null);
           Intent intent = new Intent(this, SighInActivity.class);
           startActivity(intent);
       }
    }

    @Override
    public void onTokenRefreshed(String output)
    {
        try {
            JSONObject obj = new JSONObject(output);
            SighInActivity.SaveToken(this,obj.getString("AccessToken"),obj.getString("RefreshToken"));
            refreshTokenCount++;

            // Try getting profile with latest access token
            String accessToken = PreferenceManager.getDefaultSharedPreferences(this).getString(StringConstants.AccessTokenKey, StringConstants.DefaultValue);
            GetContentTask task = new GetContentTask();
            task.delegate = this;
            task.execute(accessToken);
        }
        catch (Exception ex)
        {

        }
    }

    private class GetContentTask extends AsyncTask<String, Integer, String> {

        public AsyncResponse delegate = null;
        @Override
        protected String doInBackground(String... accessTokens) {
            String responseJSON = "";
            try {
                HttpClient httpClient = new DefaultHttpClient();
                HttpGet httpGet = new HttpGet(StringConstants.ProfileAPI);

                /*Important for android version 9 pie*/
                httpClient.getConnectionManager().getSchemeRegistry().register(
                        new Scheme("https", SSLSocketFactory.getSocketFactory(), 443)
                );

                httpGet.setHeader("Authorization", "Bearer " + accessTokens[0]);
                HttpResponse httpResponse = httpClient.execute(httpGet);
                HttpEntity entity = httpResponse.getEntity();
                if (entity != null) {
                    // A Simple JSON Response Read
                    InputStream instream = entity.getContent();
                    responseJSON = convertStreamToString(instream);
                    // now you have the string representation of the HTML request
                    System.out.println("RESPONSE: " + responseJSON);
                    System.out.println("Sttus Code: " + httpResponse.getStatusLine().getStatusCode());
                    instream.close();

                    if(httpResponse.getStatusLine().getStatusCode() == 401)
                    {
                        delegate.processRefreshToken();
                    }
                }
            } catch (Exception exception) {
                delegate.processError(exception.getMessage());
                System.out.println("exception: " + exception.getMessage());
            }

            return responseJSON;
        }

        @Override
        protected void onProgressUpdate(Integer... progress) {
            super.onProgressUpdate(progress);
        }

        @Override
        protected void onPostExecute(String jsonString) {
            super.onPostExecute(jsonString);
            delegate.processFinish(jsonString);
        }

        private String convertStreamToString(InputStream is) {

            BufferedReader reader = new BufferedReader(new InputStreamReader(is));
            StringBuilder sb = new StringBuilder();

            String line = null;
            try {
                while ((line = reader.readLine()) != null) {
                    sb.append(line + "\n");
                }
            } catch (IOException e) {
                e.printStackTrace();
            } finally {
                try {
                    is.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
            return sb.toString();
        }
    }

    private class RegreshTokenTask extends AsyncTask<String, Integer, String> {

        public AsyncResponse delegate = null;
        @Override
        protected String doInBackground(String... refreshToken) {
            String responseJSON = "";
            try {
                HttpClient httpClient = new DefaultHttpClient();
                HttpPost httpPost = new HttpPost(StringConstants.RefreshTokenAPI);

                /*Important for android version 9 pie*/
                httpClient.getConnectionManager().getSchemeRegistry().register(
                        new Scheme("https", SSLSocketFactory.getSocketFactory(), 443)
                );

                JSONObject jsonObject = new JSONObject();
                jsonObject.put("RefreshToken",refreshToken[0]);
                StringEntity se = new StringEntity(jsonObject.toString());
                System.out.println("JSon String  = "+ jsonObject.toString());
                httpPost.setEntity(se);
                httpPost.setHeader("Content-Type", "application/json");
                HttpResponse httpResponse = httpClient.execute(httpPost);
                HttpEntity entity = httpResponse.getEntity();
                if (entity != null) {
                    // A Simple JSON Response Read
                    InputStream instream = entity.getContent();
                    responseJSON = convertStreamToString(instream);
                    // now you have the string representation of the HTML request
                    System.out.println("RESPONSE: " + responseJSON);
                    System.out.println("Satus Code: " + httpResponse.getStatusLine().getStatusCode());
                    instream.close();

                    if(httpResponse.getStatusLine().getStatusCode() == 401)
                    {

                    }
                }
            } catch (Exception exception) {
                delegate.processError(exception.getMessage());
                System.out.println("exception: " + exception.getMessage());
            }

            return responseJSON;
        }

        @Override
        protected void onProgressUpdate(Integer... progress) {
            super.onProgressUpdate(progress);
        }

        @Override
        protected void onPostExecute(String jsonString) {
            super.onPostExecute(jsonString);
            delegate.onTokenRefreshed(jsonString);
        }

        private String convertStreamToString(InputStream is) {

            BufferedReader reader = new BufferedReader(new InputStreamReader(is));
            StringBuilder sb = new StringBuilder();

            String line = null;
            try {
                while ((line = reader.readLine()) != null) {
                    sb.append(line + "\n");
                }
            } catch (IOException e) {
                e.printStackTrace();
            } finally {
                try {
                    is.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
            return sb.toString();
        }
    }

}


