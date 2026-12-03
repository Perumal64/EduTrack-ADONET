(function(){'use strict';
angular.module('eduTrack',['ngRoute'])
.config(function($routeProvider,$locationProvider,$httpProvider){
  $locationProvider.hashPrefix('');
  $httpProvider.interceptors.push('jwtInterceptor');
  function page(view, controller, secure){return {templateUrl:'views/'+view+'.html',controller:controller,controllerAs:'vm',secure:secure};}
  $routeProvider.when('/login',page('login','AuthController',false))
    .when('/register',page('register','AuthController',false))
    .when('/dashboard',page('dashboard','DashboardController',true))
    .when('/courses',page('courses','CoursesController',true))
    .when('/resources',page('resources','ResourcesController',true))
    .when('/profile',page('profile','ProfileController',true))
    .otherwise({redirectTo:'/dashboard'});
})
.run(function($rootScope,$location,Session){
  $rootScope.$on('$routeChangeStart',function(event,next){
    if(next.secure && !Session.token()){event.preventDefault();$location.path('/login').search({}).replace();}
    else if(next.secure===false && Session.token()){event.preventDefault();$location.path('/dashboard').search({}).replace();}
  });
});
})();
