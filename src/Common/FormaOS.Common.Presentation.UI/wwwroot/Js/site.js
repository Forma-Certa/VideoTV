window.videoHelpers = {
    requestFullscreen: function (elementId) {
        const videoElement = document.getElementById(elementId);
        if (videoElement) {
            // Verifica se o navegador suporta a API de tela cheia
            if (videoElement.requestFullscreen) {
                videoElement.requestFullscreen();
            } else if (videoElement.mozRequestFullScreen) { // Firefox
                videoElement.mozRequestFullScreen();
            } else if (videoElement.webkitRequestFullscreen) { // Chrome, Safari, Opera
                videoElement.webkitRequestFullscreen();
            } else if (videoElement.msRequestFullscreen) { // IE/Edge
                videoElement.msRequestFullscreen();
            }
        }
    }
};