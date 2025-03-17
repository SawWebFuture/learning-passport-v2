using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEC.UWP.Helpers
{
    public static class UWPConstants
    {
        public const string PrivateFolderName = "Sangam";
        public const string PublicFolderName = ".Sangam";

        public static string AMPHtmlStringWindows = @"
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" id=""viewport""content=""width=device-width,initial-scale=1.0"" />
    <link href=""http://amp.azure.net/libs/amp/latest/skins/amp-default/azuremediaplayer.min.css"" rel=""stylesheet"">
    <script src=""http://amp.azure.net/libs/amp/latest/azuremediaplayer.min.js""></script>

    <!-- Add a wrapper div to get video to occupy full window and not leave a margin -->
    <style type=""text/css"">
        html, body {
            height: 100%;
            width:  100%;
            margin: 0;
            padding:0;
        }
        # wrapper {            
            position:absolute;
            padding:0;
            margin:0;
            top:0;
            left:0;
            width: 100%;
            height: 100%;
            min-height: 100%;
            min-width:  100%;
        }       
    </style>

</head>
<body style=""display:block;position:relative"">
    <div id=""wrapper"">
    <video id = ""azuremediaplayer"" class=""azuremediaplayer amp-default-skin amp-big-play-centered""
       poster=""{0}"" tabindex=""0"" data-setup='{ ""nativeControlsForTouch"": false}' style=""background-color:black""> </video>
    </div>

    <script>
        var myOptions = {
            fluid: true,
            autoplay: false,
            ""logo"": { ""enabled"": false },           
            controls: true,
            hotKeys: {
                ""volumeStep"": ""0.1"",
                ""seekStep"": ""5"",
                ""enableMute"": true,
                ""enableFullscreen"": true,
                ""enableNumbers"": true,
                ""enableJogStyle"": false
            },
        };
        var myPlayer = amp(""azuremediaplayer"", myOptions); 
        
        if (""{token}"") {
                myPlayer.src([{ src: ""{1}"", 
                            type: ""{type}"",
                            protectionInfo: [{
                                type: ""{protectionType}"",
		                        authenticationToken: ""{token}""
		                    }]
                        },]);
        } else { 
            myPlayer.src([{ src: ""{1}"", type: ""{type}"" }]);
           
        }
        // EventListeners
        myPlayer.addEventListener(amp.eventName.play, _ampEventHandler);
        myPlayer.addEventListener(amp.eventName.pause, _ampEventHandler);
        myPlayer.addEventListener(amp.eventName.ended, _ampEventHandler);

        amp(""azuremediaplayer"").ready(function(){
           this.load();
        });       

        function _ampEventHandler(evt) { 
        if (""play"" == evt.type) {
            invokeCSharpAction(evt.type);
            myPlayer.removeEventListener(amp.eventName.play, _ampEventHandler);
         }
          if (""pause"" == evt.type) {
               invokeCSharpAction(evt.type);
         }
          if (""ended"" == evt.type) {
               invokeCSharpAction(evt.type);
         }
        }
    </script>

</body>
</html>";
    }
}
