package com.example.mctclientapp;

public interface AsyncResponse {
    void processFinish(String output);

    void processError(String output);

    void  processRefreshToken();

    void onTokenRefreshed(String output);
}
