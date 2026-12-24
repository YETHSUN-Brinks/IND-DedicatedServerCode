var app = angular.module("shipmentApp", ['kendo.directives', 'angularUUID2']);
function dataPostService($http) {
    var getData = {};
    getData.PostData = function (url, data) {
        return $http.post(url, JSON.stringify(data),
            { headers: { 'Content-Type': 'application/json' } })
    };
    return getData;
}

function dataGetService($http) {
    var getserviceData = {};
    getserviceData.GetData = function (url) {

        return $http.get(url)
    };
    return getserviceData;
}
//---Shipment Controller Added By Rupali
function packingListController($scope, uuid2, $window, $rootScope, $controller, dataPostService, dataGetService) {
    debugger
    //get shipment details to show
    //var data = { shipmentID: $scope.ShipmentID};
    //var result = dataPostService.PostData('./getshipmentDetailsForView', data);
    //result.then(function (response) {
    //    debugger
    //    if (response.data !== null) {
    //        var data = angular.fromJson(response.data);
    //        $scope.shipment = data;
    //    }
    //});

    $scope.packingList = [];
    $scope.AddData = function (packinglistModel) {
        debugger
        if ($scope.myform.$valid) {
            //perform save
            //insert range wise Barlist in packinglist
            for (i = $scope.packinglistModel.fromBarNo; i <= $scope.packinglistModel.toBarNo; i++) {

                var list = {
                    packinglistid: uuid2.newguid(),
                    brand: $scope.packinglistModel.Brand,
                    boxmark: $scope.packinglistModel.BoxMarks,
                    barno: i,
                    weight: $scope.packinglistModel.Weight,
                    fineness: $scope.packinglistModel.Fineness,
                    statusid: 0,
                    action: "NEW"
                };
                $scope.packingList.push(list);
            }
            //bind EXISITNG packinglist data TO LIST
            var packingListGrid = $("#grdpackinglist").data("kendoGrid");

            if (packingListGrid.dataSource.data().length !== 0) {
                for (i = 0; i <= packingListGrid.dataSource.data().length - 1; i++) {

                    var list1 = {
                        packinglistid: packingListGrid.dataSource.data()[i].packinglistid,
                        brand: packingListGrid.dataSource.data()[i].brand,
                        boxmark: packingListGrid.dataSource.data()[i].boxmark,
                        barno: packingListGrid.dataSource.data()[i].barno,
                        weight: packingListGrid.dataSource.data()[i].weight,
                        fineness: packingListGrid.dataSource.data()[i].fineness,
                        statusid: packingListGrid.dataSource.data()[i].statusid,
                        action: packingListGrid.dataSource.data()[i].action
                    };
                    $scope.packingList.push(list1);
                }
            }
            //  $scope.packingList.push(packingListGrid.dataSource.data());

            packingListGrid.dataSource.data([]);
            //packingListGrid.dataSource.read(); 
            // packingListGrid.dataSource.data().push.apply(, $scope.packingList)
            packingListGrid.dataSource.data($scope.packingList);

            $scope.packingList.length = 0;
            //clear textbox
            ClearModel();
        }
    }

    $scope.insertPackingListData = function () {
        debugger
        $scope.packingList = [];
        var shipmentid = $scope.ShipmentID;
        var hawbid = $scope.HAWBID;
        //bind packinglist data to kendo grid
        var packingListGrid = $("#grdpackinglist").data("kendoGrid");

        //if (packingListGrid.dataSource.data().length != 0)
        //    $scope.packingList.push(packingListGrid.dataSource.data());

        if (packingListGrid.dataSource.data().length === 0) {
            $window.alert("Please insert packingList");
            }
        for (i = 0; i <= packingListGrid.dataSource.data().length-1; i++) {
            var list = {
                packinglistid: packingListGrid.dataSource.data()[i].packinglistid,
                hawbid_Guid: '123e4567-e89b-12d3-a456-426655440000',
                shipmentid_Guid: $rootScope.shipmentid,
                barno: packingListGrid.dataSource.data()[i].barno,
                weight: packingListGrid.dataSource.data()[i].weight,
                brand: packingListGrid.dataSource.data()[i].brand,
                boxmark: packingListGrid.dataSource.data()[i].boxmark,
                fineness: packingListGrid.dataSource.data()[i].fineness,
                statusid: packingListGrid.dataSource.data()[i].statusid,
                action: packingListGrid.dataSource.data()[i].action
            };
            $scope.packingList.push(list);
        }
        var result = dataPostService.PostData('./Insert_packingListDetails', $scope.packingList);
       
        result.then(function (response) {
            debugger
            if (response.data === null) {
                $window.alert("contact To admin");
            }
            else {
                packingListGrid.dataSource.data(response.data);
            }
            $scope.next_step = true;
        });

       
    }

    function ClearModel() {
        $scope.packinglistModel.Brand = '';
        $scope.packinglistModel.BoxMarks = '';
        $scope.packinglistModel.fromBarNo = '';
        $scope.packinglistModel.toBarNo = '';
        $scope.packinglistModel.Weight = '';
        $scope.packinglistModel.Fineness = '';
    }
}


//---Shipment Controller Adde By Ashish

function shipmentCreateController($scope, $rootScope, dataPostService, dataGetService, uuid2) {
    $rootScope.shipmentID = null;

    $scope.BindDropdownlist = function () {
        debugger;
        var res = dataGetService.GetData('./GetCommodityGroup');


        res.then(function (response) {
            debugger;
            var drop = angular.fromJson(response.data[0]);
            $scope.GroupDefault = "{{ '---Select Commodity Group--' }}";
            $scope.serviceDefault = "{{ '---Select Service--' }}";
            $scope.CarrierDefault = "{{ '---Select Carrier--' }}";
            $scope.CommGroup = angular.fromJson(response.data[0]);
            $scope.tblmodeoftransport = angular.fromJson(response.data[1]);

            $scope.tblcarrier = angular.fromJson(response.data[2]);
            $scope.TblShipmentType = angular.fromJson(response.data[3]);
            $scope.tblshipmentcontroller = angular.fromJson(response.data[4]);
            $scope.TblServiceType = angular.fromJson(response.data[5]);
            
            $scope.TypeList = angular.fromJson(response.data[7]);
            debugger;
        });
    };

    $scope.BindCascadDropList = function () {


        debugger;
        var casid = { commoditygroup_Guid: $scope.shipment.commoditygroup_Guid }

        var result = dataPostService.PostData('./GetCommodityTypeByGroupID', casid);


        //var cas = dataGetService.PostData('./GetCommodityTypeByGroupID', $scope.CommodityGrID)

        result.then(function (response) {
            $scope.Typedefault = "{{ '---Select CommodityType----' }}";
            $scope.TypeList = angular.fromJson(response.data[0]);

        });



    };

    $scope.Save_ShipmentInsert = function (shipment) {
        debugger;

        // var shipper_guid = document.getElementById('#hdnshipperGuid').value
        debugger;
        if (shipment.shipmentid != null) {
            debugger;
            var shipment_id = shipment.shipmentid;
            var commodityList = [];
            if (shipment.commodityid.length > 0) {
                debugger;

                angular.forEach(shipment.commodityid, function (item) {
                    debugger;
                    $scope.shipment.shipmentcommodityid = uuid2.newguid();
                    //$scope.shipment.commodityid = item;
                    var list = { guid_Com: item, shipmentid };
                    commodityList.push(list)
                })
                console.log(commodityList);
            }

            var res = dataPostService.PostData('./UpdateShipment', shipment);
            debugger;
            res.then(function (response) {
                if (response.data != null || response.data == "undefined") {
                    alert("Data Update Successfully");
                    $rootScope.shipment;
                    $rootScope.shipment.shipmentid;
                    alert($rootScope.shipment.shipmentid);
                }
                else {
                    alert("Error Occured");

                }
            });
        }
        else {


            debugger;
            shipment.shipmentid = uuid2.newguid();
            var commodityList = [];
            if (shipment.commodityid.length > 0) {
                debugger;

                angular.forEach(shipment.commodityid, function (item) {
                    debugger;
                    $scope.shipment.shipmentcommodityid = uuid2.newguid();
                    //$scope.shipment.commodityid = item;
                    var list = { guid_Com: item, shipmentid };
                    commodityList.push(list)
                })
                console.log(commodityList);
            }


            //if ($rootScope.shipmentID != null) {
            //    shipment.action = "UPDATE"
            //}
            //else {
            //    shipment.action=""
            //}


            shipment._commodityList = commodityList;
            debugger;

            var result = dataPostService.PostData('./InsertShipment', shipment);

            debugger;
            result.then(function (response) {
                debugger;
                if (response.data != null || response.data == "undefined") {
                    alert("Data Save Successfully");
                    $rootScope.shipmentid = response.data;
                    $("#shipmentid").val(response.data);
                }
                else {
                    debugger;
                    alert("Error Occured");

                }



            })
        }


    };
}
//---ShipmentCreation  Controller Added By Rupali
function shipmentCreationController($scope, dataPostService, dataGetService) {


    $scope.btnOpenShipment = function () {
        debugger;
        //var casid = { commoditygroup_Guid: $scope.shipment.commoditygroup_Guid }

        // var result = dataPostService.PostData('./GetCommodityTypeByGroupID', casid);
        // var shipmentid_Guid = 'A8733DEB-C419-4F32-B5C1-B31A3D912978';
        // var shipid = { shipmentid_Guid: $scope.shipment.shipmentid_Guid }
        // var shipid = { shipmentid_Guid: shipmentid_Guid }
        var entityGrid = $("#gridshipcreation").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        // var id = 'A8733DEB-C419-4F32-B5C1-B31A3D912978';
        if (selectedItem != null) {
            var data = { shipmentID: selectedItem.shipmentid };
            var result = dataPostService.PostData('./getShipmentDetails', data);
            result.then(function (response) {
                debugger

                //bind commodity details
                var commodityDetails = angular.fromJson(response.data[2]);
                var multi = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
                var selectedProducts = [];
                for (var i = 0; i < commodityDetails.length; i++) {
                    var currentcomm = commodityDetails[i].commodityid;
                    selectedProducts.push(currentcomm);
                }
                multi.value(selectedProducts);

                $scope.shipment = angular.fromJson(response.data[0]);
                //    $scope.commodity = angular.fromJson(response.data[2]);
                //    $scope.flight = angular.fromJson(response.data[1]);

                //bind HAWB details
                var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                var HAWBGriddata = angular.fromJson(response.data[3]);
                HAWBGrid.dataSource.data(HAWBGriddata);

                //bind packinglist
                var packingListGrid = $("#grdpackinglist").data("kendoGrid");
                var data = angular.fromJson(response.data[4]);
                packingListGrid.dataSource.data(data);

                $("#myShipmentModal").modal('show');
            });

            

        }
        else {
            $window.alert("please select record");
        }

    };
}

app.factory('dataPostService', dataPostService)
dataPostService.$inject = ["$http"];

app.factory('dataGetService', dataGetService)
dataGetService.$inject = ["$http"];


app.controller('shipmentCreateController', shipmentCreateController)
shipmentCreateController.$inject = ["$scope", '$rootScope', 'dataPostService', 'dataGetService', 'uuid2'];

app.controller('packingListController', packingListController);
packingListController.$inject = ["$scope", 'uuid2', '$window', '$rootScope', '$controller', 'dataPostService', 'dataGetService'];

app.controller('shipmentCreationController', shipmentCreationController)
shipmentCreationController.$inject = ["$scope", 'dataPostService', 'dataGetService'];



