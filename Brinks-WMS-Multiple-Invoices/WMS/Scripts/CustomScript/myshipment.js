var app = angular.module("shipmentApp", ['kendo.directives']);

app.controller('shipmentCreateController', function ($scope, $http) {
    $http.get('/Shipment/GetCommodityGroup')
        .then(function (response) {
            $scope.CommodityGroup = data;
        })
});

