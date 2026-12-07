export function playMovie(filename, videoElement) {
    videoElement.src = filename;
    videoElement.volume = 0;
    videoElement.play();
}

export function loadMovie(filename, videoElement) {

    try {

        videoElement.volume = 0;
        videoElement.src = filename;
        videoElement.play();
    } catch (e) {

    }

}
export function togglePlayPause(videoElement) {
    if (videoElement.paused) {
        videoElement.play();
    } else {
        videoElement.pause();
    }
}

//export function togglePlayPause(filename, videoElement) {
//    if (videoElement.paused) {
//        videoElement.volume = 0;
//        videoElement.src = filename;
//        videoElement.play();
//    } else {
//        videoElement.volume = 0;
//        videoElement.src = filename;
//        videoElement.pause();
//    }
//}

export function restartVideo(videoElement) {
    videoElement.currentTime = 0;
    videoElement.play();
}