var globalAMPPlayer = (function () {
"use strict";
    var myPlayerInstance;

    function createInstance(videoheight, posterurl) {
        if (!videoheight || videoheight.length == 0) {
            videoheight = "auto";
        }
        var myOptions = {
            techOrder: ["azureHtml5JS", "flashSS", "html5FairPlayHLS", "silverlightSS", "html5"],
            "nativeControlsForTouch": false,
            autoplay: true,
            logo: { "enabled": false },
            width: "100%",
            height: videoheight,
            poster: posterurl,
            controls: true,
            // Using Quick Start heuristic profile so that video streaming starts quickly,
            // picking up the lowest bitrate video first and then based on the client’s bandwidth
            heuristicProfile: "QuickStart",
            plugins: {
                appInsights: {
                    'debug': true
                }
            }
        };
        var myPlayer = amp("azuremediaplayer", myOptions);
        myPlayer.ready(function () {
          //  this.load();
        });
        return myPlayer;
    }

    return {
        getInstance: function (height,poster) {
            myPlayerInstance = createInstance(height, poster);
            return myPlayerInstance;
        }
    };
})();

var gettextchild = (function () {
"use strict";
    var videochild = "<video id=\"azuremediaplayer\" class=\"azuremediaplayer amp-default-skin amp-big-play-centered\" tabindex=\"0\" style=\"background-color:black\"></video>";
    return {
        getvideochild: function () {            
            return videochild;
        }
    };
})();
