module.exports=function(config){config.set({frameworks:['jasmine'],files:[
'node_modules/angular/angular.js','node_modules/angular-route/angular-route.js','node_modules/angular-mocks/angular-mocks.js',
'src/app/app.js','src/services/session.js','src/services/api.js','src/interceptors/jwt.js','src/controllers/*.js',
{pattern:'src/views/*.html',included:false,served:true},'tests/*.spec.js'],browsers:['ChromeHeadless'],reporters:['progress'],singleRun:true,client:{jasmine:{random:false}}});};
