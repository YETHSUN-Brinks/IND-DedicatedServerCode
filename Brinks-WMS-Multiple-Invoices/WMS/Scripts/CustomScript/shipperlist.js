var app = angular.module("Shipper", ['kendo.directives']);
function dataPostService($http) {
    var getData = {};
    getData.PostData = function (url, data) {
        return $http.post(url, JSON.stringify(data),
            { headers: { 'Content-Type': 'application/json' } })
    };
    return getData;

};

function dataGetService($http) {
    var getserviceData = {};
    getserviceData.GetData = function (url) {

        return $http.get(url)
    };
    return getserviceData;
};

function shipperController($scope, $rootScope, dataPostService, dataGetService) {
    $scope.detailGridOptions = function () {
        debugger;
        var res = dataGetService.GetData('./Getshipperlist');
        res.then(function (response) {
            debugger;
            $scope.Getshipper = angular.fromJson(response.data[0]);
            debugger;
        });

    };
};

app.factory('dataPostService', dataPostService)
dataPostService.$inject = ["$http"];

app.factory('dataGetService', dataGetService)
dataGetService.$inject = ["$http"];

app.controller('shipperController', shipperController)
shipmentCreateController.$inject = ["$scope", '$rootScope', 'dataPostService', 'dataGetService'];
