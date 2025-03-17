package com.example.mctclientapp;

import android.annotation.TargetApi;
import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.net.Uri;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.webkit.WebResourceError;
import android.webkit.WebResourceRequest;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.Toast;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.LinkedHashMap;
import java.util.Map;

import androidx.appcompat.app.AppCompatActivity;
import androidx.browser.customtabs.CustomTabsIntent;

public class SighInActivity extends AppCompatActivity {

    public static Context appContext;
    WebView mWebview = null;

    public static void SaveToken(Context context, String accessToken, String refreshToken) {
        SharedPreferences.Editor prefEditor = PreferenceManager.getDefaultSharedPreferences(context).edit();
        prefEditor.putString(StringConstants.AccessTokenKey, accessToken);
        prefEditor.putString(StringConstants.RefreshTokenKey, refreshToken);
        prefEditor.apply();
    }

    public static Map<String, String> splitQuery(String query) throws UnsupportedEncodingException {
        Map<String, String> query_pairs = new LinkedHashMap<String, String>();

        if (query == null || query.isEmpty() || !query.contains("#"))
            return query_pairs;

        int qsStartIndex = query.indexOf('#');
        if (query.length() - 1 < qsStartIndex + 1)
            return query_pairs;

        String qs = query.substring(qsStartIndex + 1);

        String[] pairs = qs.split("&");
        for (String pair : pairs) {
            int idx = pair.indexOf("=");
            query_pairs.put(URLDecoder.decode(pair.substring(0, idx), "UTF-8"), URLDecoder.decode(pair.substring(idx + 1), "UTF-8"));
        }
        return query_pairs;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_sigh_in);
        this.setTitle("SignIn");
        SighInActivity.appContext = this;

        if (StringConstants.Idp.equals("PHONE") || StringConstants.Idp.equals("AZUREAD")) {
            mWebview = new WebView(this);
            mWebview.getSettings().setJavaScriptEnabled(true); // enable javascript
            final Activity activity = this;
            mWebview.setWebViewClient(new WebViewClient() {
                @SuppressWarnings("deprecation")
                @Override
                public void onReceivedError(WebView view, int errorCode, String description, String failingUrl) {
                    Toast.makeText(activity, description, Toast.LENGTH_SHORT).show();
                }

                @TargetApi(android.os.Build.VERSION_CODES.M)
                @Override
                public void onReceivedError(WebView view, WebResourceRequest req, WebResourceError rerr) {
                    // Redirect to deprecated method, so you can use it in all SDK versions
                    onReceivedError(view, rerr.getErrorCode(), rerr.getDescription().toString(), req.getUrl().toString());
                }
            });
            mWebview.clearCache(true);
            mWebview.setWebViewClient(new MyWebViewClient());
            mWebview.loadUrl(StringConstants.LoginUrl);
            setContentView(mWebview);
        } else {
            CustomTabsIntent.Builder builder = new CustomTabsIntent.Builder();
            CustomTabsIntent customTabsIntent = builder.build();
            customTabsIntent.intent.addFlags(Intent.FLAG_ACTIVITY_SINGLE_TOP | Intent.FLAG_ACTIVITY_NO_HISTORY | Intent.FLAG_ACTIVITY_NEW_TASK);
            customTabsIntent.launchUrl(this, Uri.parse(StringConstants.LoginUrl));
        }
    }

    @Override
    protected void onResume() {
        super.onResume();
    }

    private class MyWebViewClient extends WebViewClient {

        @Override
        public boolean shouldOverrideUrlLoading(WebView webview, String url) {
            if (url.startsWith(StringConstants.BaseUrl + "/ExternalAuthentication/Redirect")) {
                try {
                    Map<String, String> values = SighInActivity.splitQuery(url);
                    SaveToken(SighInActivity.appContext, values.get("access_token"), values.get("refresh_token"));

                    //Intent intent = new Intent(this, HomeActivity.class);
                    Intent intent = new Intent(SighInActivity.appContext, HomeActivity.class);
                    startActivity(intent);

                } catch (UnsupportedEncodingException e) {
                    e.printStackTrace();
                }
            }
            return (false);
        }

        @Override
        public void onPageFinished(WebView view, String url) {
            // TODO Auto-generated method stub
            super.onPageFinished(view, url);
        }
    }
}
