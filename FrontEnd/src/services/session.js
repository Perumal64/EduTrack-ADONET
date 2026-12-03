(function(){'use strict';
angular.module('eduTrack').factory('Session',function($window){
  var storage=$window.sessionStorage, key='edutrack.session.v1';
  var session={user:null,accessToken:null};
  try {var saved=JSON.parse(storage.getItem(key)||'null');if(saved && typeof saved.token==='string' && saved.user){session.accessToken=saved.token;session.user=saved.user;}} catch(e){storage.removeItem(key);}
  session.save=function(data){session.accessToken=data.token;session.user=data.user;storage.setItem(key,JSON.stringify({token:data.token,user:data.user}));};
  session.clear=function(){session.user=null;session.accessToken=null;storage.removeItem(key);};
  session.token=function(){return session.accessToken;};
  session.isTeacher=function(){return !!session.user && session.user.designation==='Teacher';};
  return session;
}).factory('Notice',function($timeout){
  var timer;var notice={message:'',kind:'success'};
  notice.clear=function(){if(timer){$timeout.cancel(timer);timer=null;}notice.message='';};
  notice.show=function(message,kind){notice.clear();notice.message=message;notice.kind=kind||'success';timer=$timeout(function(){notice.message='';timer=null;},4500);};
  return notice;
});
})();
