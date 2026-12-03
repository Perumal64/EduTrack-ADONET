(function(){'use strict';
angular.module('eduTrack').factory('jwtInterceptor',function($q,$location,Session,Notice){
  function api(url){return typeof url==='string' && url.indexOf('/api/')===0;}
  function publicAuth(url){return /^\/api\/auth\/(login|register)(?:\?|$)/i.test(url||'');}
  return {request:function(config){if(api(config.url)&&!publicAuth(config.url)&&Session.token()){config.headers=config.headers||{};config.headers.Authorization='Bearer '+Session.token();}return config;},
    responseError:function(response){var url=response.config&&response.config.url;if(response.status===401&&api(url)&&!publicAuth(url)&&Session.token()){Session.clear();Notice.show('Your session ended. Please sign in again.','error');$location.path('/login').search({}).replace();}return $q.reject(response);}};
});
})();
