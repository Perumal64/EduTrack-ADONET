(function(){'use strict';
angular.module('eduTrack').factory('Api',function($http){
  var base='/api';
  function data(response){return response.data;}
  function get(path,params){return $http.get(base+path,{params:params}).then(data);}
  function post(path,body){return $http.post(base+path,body).then(data);}
  function put(path,body){return $http.put(base+path,body).then(data);}
  function remove(path){return $http.delete(base+path).then(data);}
  return {
    login:function(body){return post('/auth/login',body);},register:function(body){return post('/auth/register',body);},profile:function(){return get('/auth/me');},
    dashboard:function(){return get('/dashboard');},categories:function(){return get('/categories');},courses:function(){return get('/courses');},course:function(id){return get('/courses/'+id);},
    createCourse:function(body){return post('/courses',body);},updateCourse:function(id,body){return put('/courses/'+id,body);},deleteCourse:function(id){return remove('/courses/'+id);},
    resources:function(courseId){return get('/resources',courseId?{courseId:courseId}:{});},resource:function(id){return get('/resources/'+id);},
    createResource:function(body){return post('/resources',body);},updateResource:function(id,body){return put('/resources/'+id,body);},deleteResource:function(id){return remove('/resources/'+id);},
    error:function(response){var d=response&&response.data; if(d&&d.errors){return Object.keys(d.errors).map(function(k){return d.errors[k].join(' ');}).join(' ');}if(d&&d.message)return d.message;if(response&&response.status===403)return 'You do not have permission for this action.';if(response&&response.status===401)return 'Authentication failed. Please sign in again.';if(response&&response.status===0)return 'Could not reach the API. Check that the backend is running.';return 'The request failed. Please try again.';}
  };
});
})();
