(function ($) {
  $.extend({
    
    bb_audio: function (el, audio, method, loopCount) {
      //循环播放 次数递减至0
      $(el).on("ended", function () {
        audioObj.times--;
        if (audioObj.times > 0) {
          el.play();
        }
        else {
          $(el).trigger('close');
        }
      
      });
      //注销前后端组件
      $(el).on("close", function () {
        Audios.remove(audioObj);
        if (Audios.length === 0) {
          // call server method prepare remove dom
          audio.invokeMethodAsync(method);
        }
      });

      //初始化+播放
      if (window.Audios === undefined) window.Audios = [];
      var audioObj = {
        el: el,
        times: loopCount
      };
      Audios.push(audioObj);

      var promise = el.play();
      if (promise !== undefined) {
        promise.then(_ => {
          console.log("play started!")
        }).catch(error => {
          console.log("play was prevented!")
          
          $(el).trigger('close');
        });
      }
    },

    bb_speech: function (option) {
      if (option.text == undefined || option.text.length == 0)
        return;

      var msg = new SpeechSynthesisUtterance(option.text);
      msg.rate = 1;
      msg.lang = 'zh-CN';
      for (var i = option.loopTimes; i > 0; i--) {
        window.speechSynthesis.speak(msg);
      }
      
    }
  })
})(jQuery);
