function initApp() {
  // Install built-in polyfills to patch browser incompatibilities.
  shaka.polyfill.installAll();

  // Check to see if the browser supports the basic APIs Shaka needs.
  if (shaka.Player.isBrowserSupported()) {
    // Everything looks good!
    // initPlayer();
    const buttonLoad = document.getElementById('buttonLoad');
    buttonLoad.addEventListener('click', initPlayer);
  } else {
    // This browser does not have the minimum set of APIs we need.
    console.error('Browser not supported!');
  }
}

async function initPlayer() {
  // Create a Player instance.
  const video = document.getElementById('video');
  const ui = video['ui'];
  // const config = {
  //   overflowMenuButtons: ['quality'],
  // }
  // ui.configure(config);
  const controls = ui.getControls();
  const player = controls.getPlayer();

  // const player = new shaka.Player();
  // await player.attach(video);

  // Attach player to the window to make it easy to access in the JS console.
  window.player = player;

  // Listen for error events.
  player.addEventListener('error', onErrorEvent);
  controls.addEventListener('error', onUIErrorEvent);

  const manifestUri = document.getElementById('manifestURL').value;
  const sasToken = document.getElementById('sasToken').value;

  player.getNetworkingEngine().registerRequestFilter(function(type, request, context) {
    // MANIFEST	0	number	
    // SEGMENT	1	number
    if (type == 0 || type == 1) {
      // This is the specific header name and value the server wants:
      for (let index = 0; index < request.uris.length; index++) {
        request.uris[index] += sasToken;
      }
    }
  });

  // Try to load a manifest.
  // This is an asynchronous process.
  try {
    await player.load(manifestUri);
    // This runs if the asynchronous load is successful.
    console.log('The video has now been loaded!');
  } catch (e) {
    // onError is executed if the asynchronous load fails.
    onError(e);
  }
}

function onErrorEvent(event) {
  // Extract the shaka.util.Error object from the event.
  onError(event.detail);
}

function onError(error) {
  // Log the error.
  console.error('Error code', error.code, 'object', error);
}

function onUIErrorEvent(errorEvent) {
  // Extract the shaka.util.Error object from the event.
  onPlayerError(event.detail);
}

function initFailed(errorEvent) {
  // Handle the failure to load; errorEvent.detail.reasonCode has a
  // shaka.ui.FailReasonCode describing why.
  console.error('Unable to load the UI library!');
}

// document.addEventListener('DOMContentLoaded', initApp);

document.addEventListener('shaka-ui-loaded', initApp);

document.addEventListener('shaka-ui-load-failed', initFailed);
