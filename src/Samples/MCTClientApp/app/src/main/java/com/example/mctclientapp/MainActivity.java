package com.example.mctclientapp;

import android.content.Intent;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.view.View;
import android.widget.Button;

import androidx.appcompat.app.AppCompatActivity;

public class MainActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);
    }

    /**
     * Called when the user taps the Send button
     */
    public void onSignInClicked(View view) {
        String accessToken = PreferenceManager.getDefaultSharedPreferences(this).getString(StringConstants.AccessTokenKey, StringConstants.DefaultValue);
        Button button = (Button) view;
        String buttonText = (String) button.getText();
        String idp = buttonText.split("-")[1];

        switch (idp) {
            case "PHONE":
                StringConstants.setBaseUrl("<Place your phone auth base url here>", idp); // Ex: https://examplephoneauth.azurewebsites.net
                break;
            case "EMAIL":
                StringConstants.setBaseUrl("<Place your email auth base url here>", idp); // Ex: https://exampleemailauth.azurewebsites.net
                break;
            case "AZUREAD":
                StringConstants.setBaseUrl("<Place your azureAD auth base url here>", idp); // Ex: https://exampleazureadauth.azurewebsites.net
                break;

        }

       /* String storedIdp = PreferenceManager.getDefaultSharedPreferences(this).getString(StringConstants.IDPKey, StringConstants.DefaultValue);
        if(storedIdp != null || !storedIdp.equals(idp))
        {
            // if user has chosen different idp than previous
               SighInActivity.SaveToken(this,null, null);
        }

        SharedPreferences.Editor prefEditor = PreferenceManager.getDefaultSharedPreferences(this).edit();
        prefEditor.putString(StringConstants.IDPKey, idp);*/

        if (accessToken == null || accessToken.isEmpty() || accessToken.equals(StringConstants.DefaultValue)) {
            Intent intent = new Intent(this, SighInActivity.class);
            startActivity(intent);
        } else {
            Intent intent = new Intent(this, HomeActivity.class);           ;
            startActivity(intent);
        }
    }

    @Override
    protected void onResume() {
        super.onResume();
    }
}
