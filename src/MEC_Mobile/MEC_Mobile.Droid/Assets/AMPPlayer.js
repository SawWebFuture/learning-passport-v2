var globalAMPPlayer = (function () {
"use strict";
    var myPlayerInstance;
    function createInstance(videoheight, posterurl, autoPlay) {
        if (!videoheight || videoheight.length == 0) {
            videoheight = "auto";
        }
      
        if (!autoPlay) {
            autoPlay = false;
        }
       
        var myOptions = {
            techOrder: ["azureHtml5JS", "flashSS", "html5FairPlayHLS", "silverlightSS", "html5"],
            fluid: true,  
            "nativeControlsForTouch": false,
            autoplay: (autoPlay.toLowerCase() !== "false") ? true : false,
            logo: { "enabled": false },
            poster: posterurl,
            controls: true,
            width: "100%",
            height: videoheight,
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
        return myPlayer;
    }

    return {
        getInstance: function (height, poster, autoPlay) {
            myPlayerInstance = createInstance(height, poster, autoPlay);
            return myPlayerInstance;
        }
    };
})();

var gettextchild = (function () {
"use strict";
    var videochild = "<video id=\"azuremediaplayer\" class=\"azuremediaplayer amp-modern-skin amp-big-play-centered\" controlspreload=\"auto\" width=\"100%\" height=\"100%\" style=\"background-color:black;margin: 0px; padding: 0px\"></video>";
    return {
        getvideochild: function () {            
            return videochild;
        }
    };
})();

