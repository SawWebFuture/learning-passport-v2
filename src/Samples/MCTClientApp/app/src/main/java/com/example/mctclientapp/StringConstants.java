package com.example.mctclientapp;

public class StringConstants {
    public static String AccessTokenKey = "AccessToken";

    public static String RefreshTokenKey = "RefreshToken";

    public static String DefaultValue = "default";

    public static String BaseUrl;
    public static String LoginUrl;
    public static String AndroidScheme = "devsangam";
    public static String ProfileAPI;
    public static String RefreshTokenAPI;
    public static String Idp;
    public static void setBaseUrl(String url, String idp)
    {
        BaseUrl = url;
        LoginUrl = BaseUrl + "/ExternalAuthentication/Login";
        ProfileAPI = BaseUrl + "/api/v2/Profile";
        RefreshTokenAPI = BaseUrl + "/api/v1/ExternalAuthToken/RefreshToken/"+idp;
        Idp = idp;
    }
}
