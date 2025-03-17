package net.azurefd.devsangam.twa;

/**
 * Constants class for commonly used values
 * in the Trusted Web Activity android codebase
 */
public class Constants {
    /**
     * Intent URI query parameter key for getting file URL
     * to initiate download from (SAS URL)
     */
    public static final String URL_INTENT_QUERY_PARAM = "url";

    /**
     * Intent URI query parameter key for getting file name
     * for the initiated file download
     */
    public static final String FILENAME_INTENT_QUERY_PARAM = "fileName";

    /**
     * Intent URI query parameter key for getting the content type
     * of the file being downloaded
     */
    public static final String CONTENT_TYPE_INTENT_QUERY_PARAM = "contentType";
}
