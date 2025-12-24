$(function() {
//window.addEventListener('load', function() {
  window.setTimeout(function() {
    var bubble = new google.bookmarkbubble.Bubble();

    var parameter = 'bmb=1';

    bubble.hasHashParameter = function() {
      return window.location.hash.indexOf(parameter) != -1;
    };

    bubble.setHashParameter = function() {
      if (!this.hasHashParameter()) {
        window.location.hash += parameter;
      }
    };

    bubble.getViewportHeight = function() {
      // console.log(window.innerHeight)
      // console.log($("html").css("zoom"));
      // return $('#main_body').height();
      return parseInt(window.innerHeight / $("html").css("zoom"), 10);
    };

    bubble.showIfAllowed();
  }, 1000);
//}, false);
});
