package com.example.mctclientapp;

import androidx.appcompat.app.AppCompatActivity;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;

import java.io.UnsupportedEncodingException;
import java.util.Map;


public class AuthCallbackActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_auth_callback);
        try {
            AuthenticationHelper.OnResume(this.getIntent(), this);
            Intent intent = new Intent(this, HomeActivity.class);
            startActivity(intent);
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
        }
        this.finish();
    }

    public static class AuthenticationHelper {

        public static void OnResume(Intent intent, Context context) throws UnsupportedEncodingException {
            String url = intent.getData().toString().replace(StringConstants.AndroidScheme, StringConstants.BaseUrl + "/");
            Map<String, String> values = SighInActivity.splitQuery(url);
            SighInActivity.SaveToken(context,values.get("access_token"), values.get("refresh_token"));

        }
    }
}


