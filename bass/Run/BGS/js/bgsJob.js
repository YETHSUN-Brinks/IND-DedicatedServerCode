
var activeAjaxConnections = 0;
var isFirstTimeLoad = true;
$(function () {
    setTimeout(CheckAjax, 100);
    setTimeout(DoNotCall, 100);
});
function DoNotCall() {
    isFirstTimeLoad: false;
}
function CheckAjax() {
    if (activeAjaxConnections === 0) {
        $(".StopLoaderGIF").hide();
    }
    else {
        $(".StopLoaderGIF").show();
    }
    setTimeout(CheckAjax, 150);
}

function goBack() {
    window.history.back();
}
$(document).ready(function () {
    bindPickupBranchStateCityCustomerLocation();
    bindDeliveryBranchStateCityCustomerLocation();
    bindTransferBranchStateCityCustomerLocation();
});

function bindPickupBranchStateCityCustomerLocation() {
    $.ajax({
        type: "POST",
        url: 'bgsjob.aspx/getLoadBGSData',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response.d);
            var branchList = results.branchL;
            var StateList = results.StateL;
            var billingCustomerL = results.billingCustomerL;
            var customerList = results.customerL;
            var statusList = results.statusL;
            var isBGSTransferJobTabVisible = results.isBGSTransferJobTabVisible;
            var SaveAsDraftCount = results.clsJobCount.SaveAsDraftCount;
            var NotAddedInRouteCount = results.clsJobCount.NotAddedInRouteCount;
            $("#ddlPickupBranch").empty();
            $("#ddlSearchBranch").empty();
            $("#ddlPickupState").empty();
            $("#ddlPickupCustomer").empty();
            $("#ddlSearchStatus").empty();
            $("#ddlSearchBilling").empty();
            $("#ddlDeliveryBilling").empty();
            $("#wmsPendingCount").text('0');
            $("#wmsPendingCount").text(SaveAsDraftCount);
            $("#wmsNotAssignCount").text('0');
            $("#wmsNotAssignCount").text(NotAddedInRouteCount);
            $("#hdnisBGSTransferJobTabVisible").val(isBGSTransferJobTabVisible);

            if (isBGSTransferJobTabVisible === "True") {
                $('a#nav_Three').removeClass("disabledbtn");
            }
            // $("#ddlPickupLocation").empty();
            if (branchList.length !== 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlPickupBranch").append(options1);
                $("#ddlSearchBranch").append(options1);
                for (var a = 0; a < branchList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + branchList[a].branchid + '>' + branchList[a].branchname + '</option>';
                    $("#ddlPickupBranch").append(bill1);
                    $("#ddlSearchBranch").append(bill1);
                }
            }
            if (StateList.length !== 0) {
                var options2 = "<option value=''>--Select--</option>";
                $("#ddlPickupState").append(options2);
                for (var b = 0; b < StateList.length; b++) {
                    var bill2 = "";
                    bill2 = '<option value=' + StateList[b].stateid + '>' + StateList[b].statename + '</option>';
                    $("#ddlPickupState").append(bill2);
                }
            }
            if (customerList.length !== 0) {
                var options4 = "<option value=''>--Select--</option>";
                $("#ddlPickupCustomer").append(options4);
                for (var d = 0; d < customerList.length; d++) {
                    var bill4 = "";
                    bill4 = '<option value=' + customerList[d].customerid + '>' + customerList[d].customername + '</option>';
                    $("#ddlPickupCustomer").append(bill4);
                }
            }
            if (statusList.length !== 0) {
                var options5 = "<option value=''>--Select--</option>";
                $("#ddlSearchStatus").append(options5);
                for (var e = 0; e < statusList.length; e++) {
                    var bill5 = "";
                    bill5 = '<option value=' + statusList[e].statusid + '>' + statusList[e].statusname + '</option>';
                    $("#ddlSearchStatus").append(bill5);
                }
            }
           // if (billingCustomerL.length !== 0) {

            if (billingCustomerL.length === 1) {
                var options96 = "<option value=''>--Select--</option>";
                $("#ddlSearchBilling").append(options96);
                $("#ddlDeliveryBilling").empty();
                var bill16 = "";
                bill16 = '<option value=' + billingCustomerL[0].billtocustomerid + '>' + billingCustomerL[0].billtocustomer + '</option>';
                $("#ddlDeliveryBilling").append(bill16);
                $("#ddlSearchBilling").append(bill16);
            }
            else {
                $("#ddlDeliveryBilling").empty();
                var options6 = "<option value='0'>--Select--</option>";
                var option6 = "<option value=''>--Select--</option>";
                $("#ddlSearchBilling").append(option6);
                $("#ddlDeliveryBilling").append(options6);

                for (var f = 0; f < billingCustomerL.length; f++) {
                    var bill6 = "";
                    bill6 = '<option value=' + billingCustomerL[f].billtocustomerid + '>' + billingCustomerL[f].billtocustomer + '</option>';
                    $("#ddlSearchBilling").append(bill6);
                   // $("#ddlPickupBilling").append(bill6);
                    $("#ddlDeliveryBilling").append(bill6);
                }
            }

            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function bindDeliveryBranchStateCityCustomerLocation() {
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/getBranchState',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var results = JSON.parse(response.d);
            var branchList = results.branchL;
            var StateList = results.StateL;
            var cityList = results.cityL;
            var customerList = results.customerL;
            var commodityList = results.commodityL;
            var WeightUnitL = results.WeightUnitL;
            var qtyList = results.qtyL;
            var isBGSTransferJobTabVisible = results.isBGSTransferJobTabVisible;
            var SaveAsDraftCount = results.clsJobCount.SaveAsDraftCount;
            var NotAddedInRouteCount = results.clsJobCount.NotAddedInRouteCount;
            $("#ddlDeliveryBranch").empty();
            $("#ddlDeliveryState").empty();
            $("#ddlDeliveryQtyType").empty();
            $("#ddlDeliveryCustomer").empty();
            $("#ddlDeliveryCommodity").empty();
            $("#ddlSearchCommodity").empty();
            $("#ddlDelivedryUnit").empty();
            $("#ddlNetUnit").empty();
            $("#wmsPendingCount").text('0');
            $("#wmsPendingCount").text(SaveAsDraftCount);
            $("#wmsNotAssignCount").text('0');
            $("#wmsNotAssignCount").text(NotAddedInRouteCount);
            $("#hdnisBGSTransferJobTabVisible").val(isBGSTransferJobTabVisible);

            if (isBGSTransferJobTabVisible === "True")
            {
                $('a#nav_Three').removeClass("disabledbtn");
            }

            if (branchList.length !== 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlDeliveryBranch").append(options1);
                for (var a = 0; a < branchList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + branchList[a].branchid + '>' + branchList[a].branchname + '</option>';
                    $("#ddlDeliveryBranch").append(bill1);
                }
            }
            if (StateList.length !== 0) {
                var options2 = "<option value=''>--Select--</option>";
                $("#ddlDeliveryState").append(options2);
                for (var b = 0; b < StateList.length; b++) {
                    var bill2 = "";
                    bill2 = '<option value=' + StateList[b].stateid + '>' + StateList[b].statename + '</option>';
                    $("#ddlDeliveryState").append(bill2);
                }
            }
            if (qtyList.length !== 0) {
                var options3 = "<option value=''>--Select--</option>";
                $("#ddlDeliveryQtyType").append(options3);
                for (var c = 0; c < qtyList.length; c++) {
                    var bill3 = "";
                    bill3 = '<option value=' + qtyList[c].typeid + '>' + qtyList[c].type + '</option>';
                    $("#ddlDeliveryQtyType").append(bill3);
                }
            }
            if (customerList.length !== 0) {
                var options4 = "<option value=''>--Select--</option>";
                $("#ddlDeliveryCustomer").append(options4);
                for (var d = 0; d < customerList.length; d++) {
                    var bill4 = "";
                    bill4 = '<option value=' + customerList[d].customerid + '>' + customerList[d].customername + '</option>';
                    $("#ddlDeliveryCustomer").append(bill4);
                }
            }
            if (commodityList.length !== 0) {
                var options5 = "<option value=''>--Select--</option>";
                $("#ddlDeliveryCommodity").append(options5);
                $("#ddlSearchCommodity").append(options5);
                for (var e = 0; e < commodityList.length; e++) {
                    var bill5 = "";
                    bill5 = '<option value=' + commodityList[e].commodityid + '>' + commodityList[e].commodityname + '</option>';
                    $("#ddlDeliveryCommodity").append(bill5);
                    $("#ddlSearchCommodity").append(bill5);
                }
            }
            if (WeightUnitL.length !== 0) {
                var options6 = "<option value=''>--Select--</option>";
                $("#ddlDelivedryUnit").append(options6);
                $("#ddlNetUnit").append(options6);
                for (var f = 0; f < WeightUnitL.length; f++) {
                    var bill6 = "";
                    bill6 = '<option value=' + WeightUnitL[f].unitid + '>' + WeightUnitL[f].unitSymbole + '</option>';
                    $("#ddlDelivedryUnit").append(bill6);
                    $("#ddlNetUnit").append(bill6);
                }
            }

            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function bindTransferBranchStateCityCustomerLocation() {
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/getBranchState',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var results = JSON.parse(response.d);
            var branchList = results.branchL;
            var customerList = results.customerL;
            var billingCustomerList = results.billingCustomerL;
            var commodityList = results.commodityL;
            var WeightUnitL = results.WeightUnitL;
            var qtyList = results.qtyL;
            var SaveAsDraftCount = results.clsJobCount.SaveAsDraftCount;
            var NotAddedInRouteCount = results.clsJobCount.NotAddedInRouteCount;
            $("#ddlTransferFromBranch").empty();
            $("#ddlTransferToBranch").empty();
            $("#ddlTransferQtyType").empty();
            $("#ddlTransferBilling").empty();
            $("#ddlTransferCustomer").empty();
            $("#ddlTransferCommodity").empty();
            $("#ddlTransferUnit").empty();
            $("#ddlTransferNetUnit").empty();
            $("#wmsPendingCount").text('0');
            $("#wmsPendingCount").text(SaveAsDraftCount);
            $("#wmsNotAssignCount").text('0');
            $("#wmsNotAssignCount").text(NotAddedInRouteCount);

            if (branchList.length !== 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlTransferFromBranch").append(options1);
                $("#ddlTransferToBranch").append(options1);
                for (var a = 0; a < branchList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + branchList[a].branchid + '>' + branchList[a].branchname + '</option>';
                    $("#ddlTransferFromBranch").append(bill1);
                    $("#ddlTransferToBranch").append(bill1);
                }
            }
            if (qtyList.length !== 0) {
                var options3 = "<option value=''>--Select--</option>";
                $("#ddlTransferQtyType").append(options3);
                for (var c = 0; c < qtyList.length; c++) {
                    var bill3 = "";
                    bill3 = '<option value=' + qtyList[c].typeid + '>' + qtyList[c].type + '</option>';
                    $("#ddlTransferQtyType").append(bill3);
                }
            }
            if (customerList.length !== 0) {
                var options4 = "<option value=''>--Select--</option>";
                $("#ddlTransferCustomer").append(options4);
                for (var d = 0; d < customerList.length; d++) {
                    var bill4 = "";
                    bill4 = '<option value=' + customerList[d].customerid + '>' + customerList[d].customername + '</option>';
                    $("#ddlTransferCustomer").append(bill4);
                }
            }

            if (commodityList.length !== 0) {
                var options5 = "<option value=''>--Select--</option>";
                $("#ddlTransferCommodity").append(options5);
                for (var e = 0; e < commodityList.length; e++) {
                    var bill5 = "";
                    bill5 = '<option value=' + commodityList[e].commodityid + '>' + commodityList[e].commodityname + '</option>';
                    $("#ddlTransferCommodity").append(bill5);
                }
            }
            if (WeightUnitL.length !== 0) {
                var options6 = "<option value=''>--Select--</option>";
                $("#ddlTransferUnit").append(options6);
                $("#ddlTransferNetUnit").append(options6);
                for (var f = 0; f < WeightUnitL.length; f++) {
                    var bill6 = "";
                    bill6 = '<option value=' + WeightUnitL[f].unitid + '>' + WeightUnitL[f].unitSymbole + '</option>';
                    $("#ddlTransferUnit").append(bill6);
                    $("#ddlTransferNetUnit").append(bill6);
                }
            }
            if (billingCustomerList.length !== 0) {
                var options7 = "<option value=''>--Select--</option>";
                $("#ddlTransferBilling").append(options7);
                for (var g = 0; g < billingCustomerList.length; g++) {
                    var bill7 = "";
                    bill7 = '<option value=' + billingCustomerList[g].billtocustomerid + '>' + billingCustomerList[g].billtocustomer + '</option>';
                    //bill6 = '<option value=' + billingCustomerL[f].billtocustomerid + '>' + billingCustomerL[f].billtocustomer + '</option>';
                    $("#ddlTransferBilling").append(bill7);
                }
            }

            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlPickupCustomer").change(function () {
    $('#ddlPickupState').prop('selectedIndex', 0);
    $('#ddlPickupCity').prop('selectedIndex', 0);
});
$("#ddlPickupState").change(function () {
    $('#ddlPickupCity').prop('selectedIndex', 0);
    BindPickupCity();
});

function BindPickupCity() {
    var stateID = $('#ddlPickupState option:selected').val();
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetBGSCityData',
        data: '{stateID:"' + stateID + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var cityList = JSON.parse(response.d);
                $("#ddlPickupCity").empty();
                if (cityList.length !== 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlPickupCity").append(options1);
                    for (var c = 0; c < cityList.length; c++) {
                        var bill3 = "";
                        bill3 = '<option value=' + cityList[c].cityid + '>' + cityList[c].cityname + '</option>';
                        $("#ddlPickupCity").append(bill3);
                    }
                }
                else {
                    $("#ddlPickupCity").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlPickupCity").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlPickupCity").change(function () {
    BindPickupLocation();
});

function BindPickupLocation() {
    var pCustomer = $('#ddlPickupCustomer option:selected').val();
    var pState = $('#ddlPickupState option:selected').val();
    var pCity = $('#ddlPickupCity option:selected').val();
    if (pCustomer === "" || pCustomer === null) {
        alert("Please Select Pickup Customer");
        return false;
    }
    if (pState === "" || pState === null) {
        alert("Please Select Pickup State");
        return false;
    }
    if (pCity === "" || pCity === null) {
        alert("Please Select Pickup City");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsJobLocation',
        data: '{PickupCustomer:"' + pCustomer + '",PickupState:"' + pState + '",PickupCity:"' + pCity + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var locationList = JSON.parse(response.d);
                $("#ddlPickupLocation").empty();
                if (locationList.length !== 0) {
                    var options5 = "<option value=''>--Select--</option>";
                    $("#ddlPickupLocation").append(options5);
                    for (var e = 0; e < locationList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + locationList[e].locationId + '>' + locationList[e].locationName + '</option>';
                        $("#ddlPickupLocation").append(bill5);
                    }
                }
                else {
                    $("#ddlPickupLocation").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlPickupLocation").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

//------ Delivery
$("#ddlDeliveryCustomer").change(function () {
    $('#ddlDeliveryState').prop('selectedIndex', 0);
    $('#ddlDeliveryCity').prop('selectedIndex', 0);
});
$("#ddlDeliveryState").change(function () {
    $('#ddlDeliveryCity').prop('selectedIndex', 0);
    BindDeliveryCity();
});
function BindDeliveryCity() {
    var stateID = $('#ddlDeliveryState option:selected').val();
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetBGSCityData',
        data: '{stateID:"' + stateID + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var cityList = JSON.parse(response.d);
                $("#ddlDeliveryCity").empty();
                if (cityList.length !== 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlDeliveryCity").append(options1);
                    for (var c = 0; c < cityList.length; c++) {
                        var bill3 = "";
                        bill3 = '<option value=' + cityList[c].cityid + '>' + cityList[c].cityname + '</option>';
                        $("#ddlDeliveryCity").append(bill3);
                    }
                }
                else {
                    $("#ddlDeliveryCity").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlDeliveryCity").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlDeliveryCity").change(function () {
    BindDeliveryLocation();
});

function BindDeliveryLocation() {
    var dCustomer = $('#ddlDeliveryCustomer option:selected').val();
    var dState = $('#ddlDeliveryState option:selected').val();
    var dCity = $('#ddlDeliveryCity option:selected').val();
    var jobType = $("#hdnJobTypeWMS").val();
    if (dCustomer === "" || dCustomer === null) {
        alert("Please Select Delivery Customer");
        return false;
    }
    if (dState === "" || dState === null) {
        alert("Please Select Delvery State");
        return false;
    }
    if (dCity === "" || dCity === null) {
        alert("Please Select Delivery City");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsJobLocation',
        data: '{PickupCustomer:"' + dCustomer + '",PickupState:"' + dState + '",PickupCity:"' + dCity + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var locationList = JSON.parse(response.d);
                $("#ddlDeliveryLocation").empty();
                if (locationList.length !== 0) {
                    var options5 = "<option value=''>NA</option>";
                    $("#ddlDeliveryLocation").append(options5);
                    for (var e = 0; e < locationList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + locationList[e].locationId + '>' + locationList[e].locationName + '</option>';
                        $("#ddlDeliveryLocation").append(bill5);
                    }
                }
                //if (jobType === "WMS") {
                //    $("#ddlDeliveryLocation").empty();
                //    var options01 = "<option value=''>NA</option>";
                //    $("#ddlDeliveryLocation").append(options01);
                //}
                else {
                    $("#ddlDeliveryLocation").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlDeliveryLocation").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


$("#ddlDeliveryCommodity").change(function () {
    BindSubcommodity();
});

function BindSubcommodity() {
    var parentcommodityid = $('#ddlDeliveryCommodity option:selected').val();
    if (parentcommodityid === "" || parentcommodityid === null) {
        alert("Please Select Delivery Commodity");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsSubCommodity',
        data: '{parentcommodityid:"' + parentcommodityid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var subCommodityList = JSON.parse(response.d);
                $("#ddlDeliverySubCommodity").empty();
                if (subCommodityList.length !== 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlDeliverySubCommodity").append(options1);
                    for (var e = 0; e < subCommodityList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + subCommodityList[e].commodityid + '>' + subCommodityList[e].commodityname + '</option>';
                        $("#ddlDeliverySubCommodity").append(bill5);
                    }
                }
                else {
                    $("#ddlDeliverySubCommodity").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlDeliverySubCommodity").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlPickupBranch").change(function () {
    var branchid = $(this).val();
    bindRouteData();
});

$("#txtPickupDate").change(function () {
    bindRouteData();
});

function bindRouteData() {
    var pickupDate = $("#txtPickupDate").val();
    var branchid = $('#ddlPickupBranch option:selected').val();
    if (branchid === "" || branchid === null) {
        alert("Please Select Pickup Branch");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsRouteData',
        data: '{pickupDate:"' + pickupDate + '",branchid:"' + branchid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var routeList = JSON.parse(response.d);
                $("#ddlPickupRoute").empty();
                if (routeList.length !== 0) {
                    var options5 = "<option value=''>--Select--</option>";
                    $("#ddlPickupRoute").append(options5);
                    for (var e = 0; e < routeList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + routeList[e].dailyrunid + '>' + routeList[e].routeno + '</option>';
                        $("#ddlPickupRoute").append(bill5);
                    }
                }
                else {
                    $("#ddlPickupRoute").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlPickupRoute").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function resetPickupData() {
    $('#ddlPickupBranch').prop('selectedIndex', 0);
    $('#ddlPickupCustomer').prop('selectedIndex', 0);
    //$('#ddlPickupBilling').prop('selectedIndex', 0);
    $('#ddlPickupState').prop('selectedIndex', 0);
    $('#ddlPickupCity').prop('selectedIndex', 0);
    $('#ddlPickupLocation').prop('selectedIndex', 0);
    $('#ddlPickupRoute').prop('selectedIndex', 0);
    $("#txtPickupAddress").val('');
    $("#txtPickupPincode").val('');
    $("#txtPickupDate").val('');
    $("#txtPickupCustomerRef").val('');
    $("#txtPickupMOBNo").val('');
    $("#lblPickupResult").empty();
    $('#btnPickupSaveData').removeClass("disabledbtn");
    $('#btnAddNewPickup').addClass("disabledbtn");

}
function resetDeliveryData() {
    $('#ddlDeliveryBranch').prop('selectedIndex', 0);
    $('#ddlDeliveryCommodity').prop('selectedIndex', 0);
    $('#ddlDeliverySubCommodity').prop('selectedIndex', 0);
    $('#ddlDeliveryCustomer').prop('selectedIndex', 0);
    $('#ddlDeliveryBilling').prop('selectedIndex', 0);
    $('#ddlDeliveryCity').prop('selectedIndex', 0);
    $('#ddlDeliveryState').prop('selectedIndex', 0);
    $('#ddlDeliveryLocation').prop('selectedIndex', 0);
    $('#ddlDelivedryUnit').prop('selectedIndex', 0);
    $('#ddlNetUnit').prop('selectedIndex', 0);
    $('#ddlDeliveryQtyType').prop('selectedIndex', 0);
    $('#ddlDeliveryRoute').prop('selectedIndex', 0);
    $("#txtDeliveryQTY").val('');
    $("#txtDeliveryPincode").val('');
    $("#txtNetWeight").val('');
    $("#txtDeliveryGrossWeight").val('');
    $("#txtDeliveryAddress").val('');
    $("#txtDeliveryCustomerRef").val('');
    $("#txtDeliveryDate").val('');
    $("#txtDeliverydeclaredvalue").val('');
    $("#txtDeliveryMOBNo").val('');
    $("#lblDeliveryResult").empty();
    $('#btnDeliverySaveData').removeClass("disabledbtn");
    $('#btnAddNewDelivery').addClass("disabledbtn");
}

function resetTransferData() {
    $('#ddlTransferFromBranch').prop('selectedIndex', 0);
    $('#ddlTransferToBranch').prop('selectedIndex', 0);
    $('#ddlTransferBilling').prop('selectedIndex', 0);
    $('#ddlTransferCustomer').prop('selectedIndex', 0);
    $('#ddlTransferCommodity').prop('selectedIndex', 0);
    $('#ddlTransferSubCommodity').prop('selectedIndex', 0);
    $('#ddlTransferQtyType').prop('selectedIndex', 0);
    $('#ddlTransferUnit').prop('selectedIndex', 0);
    $('#ddlTransferRoute').prop('selectedIndex', 0);
    $("#txtTransferQTY").val('');
    $("#txtTransferGrossWeight").val('');
    $("#txtTransferNetWeight").val('');
    $("#txtTransferDate").val('');
    $("#txtTransferCustomerRef").val('');
    $("#txtTransferMOBNo").val('');
    $("#lblTransferResult").empty();
    $('#btnTransferSaveData').removeClass("disabledbtn");
    //$('#btnAddNewTransfer').removeClass("disabledbtn");
    $('#btnAddNewTransfer').addClass("disabledbtn");

}


function submitPickupData() {
    var branchID = $('#ddlPickupBranch option:selected').val();
    var customerID = $('#ddlPickupCustomer option:selected').val();
    var customerName = $('#ddlPickupCustomer option:selected').text();
    var billtocustomerid = $('#ddlPickupBilling option:selected').val();
    var billtocustomername = $('#ddlPickupBilling option:selected').text();
    var stateID = $("#ddlPickupState option:selected").val();
    var cityid = $("#ddlPickupCity option:selected").val();
    var pickupCity = $("#ddlPickupCity option:selected").text();
    var locationid = $('#ddlPickupLocation option:selected').val();
    var address = $("#txtPickupAddress").val();
    var pincode = $("#txtPickupPincode").val();
    var pickupDate = $("#txtPickupDate").val();
    var dailyrunid = $('#ddlPickupRoute option:selected').val();
    var customer_ref_no = $("#txtPickupCustomerRef").val();
    var PickupMOBNo = $("#txtPickupMOBNo").val();
    if (locationid === null || locationid === "") {
        locationid = "0";
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (branchID === "" || branchID === null || branchID === undefined) {
        alert("Please select pickup branch");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select pickup customer");
        return false;
    }
    if (billtocustomerid === "" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select pickup billing customer");
        return false;
    }
    if (stateID === "" || stateID === null || stateID === undefined) {
        alert("Please select pickup state");
        return false;
    }
    if (cityid === "" || cityid === null || cityid === undefined) {
        alert("Please select pickup city");
        return false;
    }
    if (address === "" || address === null || address === undefined) {
        alert("Please Enter address");
        return false;
    }
    if (pincode === "" || pincode === null || address === undefined) {
        alert("Please Enter pickup pincode");
        return false;
    }
    if (pickupDate === "" || pickupDate === null || pickupDate === undefined) {
        alert("Please Enter pickup date");
        return false;
    }
    var bgsPickup = {};
    bgsPickup.branchid = branchID;
    bgsPickup.customerid = customerID;
    bgsPickup.customername = customerName;
    bgsPickup.billtocustomerid = billtocustomerid;
    bgsPickup.billtocustomername = billtocustomername;
    bgsPickup.stateid = stateID;
    bgsPickup.cityid = cityid;
    bgsPickup.locationid = locationid;
    bgsPickup.commodityid = 0;
    bgsPickup.subcommodityid = 0;
    bgsPickup.jobtype = "PICKUP";
    bgsPickup.jobdate = pickupDate;
    bgsPickup.address = address;
    bgsPickup.pincode = pincode;
    bgsPickup.qty = 0;
    bgsPickup.QtyTypeID = 0;
    bgsPickup.grossweight = "";
    bgsPickup.grossweight_unitid = 0;
    bgsPickup.grossweight_unitType = "";
    bgsPickup.netweight = "";
    bgsPickup.netweight_unitid = 0;
    bgsPickup.netweight_unitType = "";
    bgsPickup.declaredvalue = "";
    bgsPickup.customer_ref_no = customer_ref_no;
    bgsPickup.dailyrunid = dailyrunid;
    bgsPickup.mawbno = PickupMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBData',
        data: '{job: ' + JSON.stringify(bgsPickup) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblPickupResult").empty();
                var result = job.returnMessage;
                var finalString = result.substring(0, 42) + "....";
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblPickupResult").append(htmlData);
                if (job.retval === "Success") {
                    $('#btnPickupSaveData').removeClass("disabledbtn");
                    $('#btnPickupSaveData').addClass("disabledbtn");
                    $('#btnAddNewPickup').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function submitDeliveryData() {
    var jobid = $("#txtBGSJOBID").val();
    var branchID = $('#ddlDeliveryBranch option:selected').val();
    var customerID = $('#ddlDeliveryCustomer option:selected').val();
    var customerName = $('#ddlDeliveryCustomer option:selected').text();
    var billtocustomerid = $('#ddlDeliveryBilling option:selected').val();
    var billtocustomername = $('#ddlDeliveryBilling option:selected').text();
    var stateID = $("#ddlDeliveryState option:selected").val();
    var cityid = $("#ddlDeliveryCity option:selected").val();
    var DeliveryCity = $("#ddlDeliveryCity option:selected").text();
    var locationid = $('#ddlDeliveryLocation option:selected').val();
    var address = $("#txtDeliveryAddress").val();
    var pincode = $("#txtDeliveryPincode").val();
    var deliveryDate = $("#txtDeliveryDate").val();
    var dailyrunid = $('#ddlDeliveryRoute option:selected').val();
    var customer_ref_no = $("#txtPickupCustomerRef").val();
    var DeliveryCommodity = $('#ddlDeliveryCommodity option:selected').val();
    var DeliverySubCommodity = $('#ddlDeliverySubCommodity option:selected').val();
    var QTY = $('#txtDeliveryQTY').val();
    var QtyTypeID = $('#ddlDeliveryQtyType option:selected').val();
    var grossweight = $('#txtDeliveryGrossWeight').val();
    var deliveryUnitID = $('#ddlDelivedryUnit option:selected').val();
    var deliveryUnitType = $('#ddlDelivedryUnit option:selected').text();
    var NetWeight = $('#txtNetWeight').val();
    var NetWeightUnitID = $('#ddlNetUnit option:selected').val();
    var NetWeightUnitType = $('#ddlNetUnit option:selected').text();
    var Declaredvalue = $("#txtDeliverydeclaredvalue").val();
    var deliverytype = $("input[type='radio'][name='chkDeliveryType']:checked").val();
    var DeliveryMOBNo = $("#txtDeliveryMOBNo").val();
    
    if (branchID === "" || branchID === null || branchID === undefined) {
        alert("Please select Delivery branch");
        return false;
    }
    if (locationid === null || locationid === "") {
        locationid = "0";
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (DeliveryCommodity === "" || DeliveryCommodity === null || DeliveryCommodity === undefined) {
        alert("Please select Delivery Commodity");
        return false;
    }
    if (DeliverySubCommodity === "" || DeliverySubCommodity === null || DeliverySubCommodity === undefined) {
        alert("Please select Delivery SubCommodity");
        return false;
    }
    if (billtocustomerid === "" || billtocustomerid === "0" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select billing Customer");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select Delivery Customer");
        return false;
    }
    if (stateID === "" || stateID === null || stateID === undefined) {
        alert("Please select Delivery State");
        return false;
    }
    if (cityid === "" || cityid === null || cityid === undefined) {
        alert("Please select Delivery City");
        return false;
    }
    if (pincode === "" || pincode === null || address === undefined) {
        alert("Please Enter Delivery Pincode");
        return false;
    }
    if (QTY === "" || QTY === null || QTY === undefined) {
        alert("Please enter Delivery QTY.");
        return false;
    }
    if (QtyTypeID === "" || QtyTypeID === null || QtyTypeID === undefined) {
        alert("Please select Delivery QTY Type");
        return false;
    }
    if (grossweight === "" || grossweight === null || grossweight === undefined) {
        alert("Please Enter Delivery Gross Weight");
        return false;
    }
    if (deliveryUnitID === "" || deliveryUnitID === null || deliveryUnitID === undefined) {
        alert("Please select Delivery Unit");
        return false;
    }
    if (NetWeight === "" || NetWeight === null || NetWeight === undefined) {
        alert("Please Enter Delivery net Weight");
        return false;
    }
    if (NetWeightUnitID === "" || NetWeightUnitID === null || NetWeightUnitID === undefined) {
        alert("Please Select Delivery NetWeight Unit");
        return false;
    }
    if (address === "" || address === null || address === undefined) {
        alert("Please Enter Delivery Address");
        return false;
    }
    if (deliveryDate === "" || deliveryDate === null || deliveryDate === undefined) {
        alert("Please Enter Delivery Date");
        return false;
    }
    if (deliverytype === "" || deliverytype === null || deliverytype === undefined) {
        alert("Please Select Delivery Type");
        return false;
    }
    var bgsDeliveryData = {};
    bgsDeliveryData.jobid = jobid;
    bgsDeliveryData.branchid = branchID;
    bgsDeliveryData.customerid = customerID;
    bgsDeliveryData.customername = customerName;
    bgsDeliveryData.billtocustomerid = billtocustomerid;
    bgsDeliveryData.billtocustomername = billtocustomername;
    bgsDeliveryData.stateid = stateID;
    bgsDeliveryData.cityid = cityid;
    bgsDeliveryData.locationid = locationid;
    bgsDeliveryData.commodityid = DeliveryCommodity;
    bgsDeliveryData.subcommodityid = DeliverySubCommodity;
    bgsDeliveryData.jobtype = "DELIVERY";
    bgsDeliveryData.jobdate = deliveryDate;
    bgsDeliveryData.address = address;
    bgsDeliveryData.pincode = pincode;
    bgsDeliveryData.qty = QTY;
    bgsDeliveryData.QtyTypeID = QtyTypeID;
    bgsDeliveryData.grossweight = grossweight;
    bgsDeliveryData.grossweight_unitid = deliveryUnitID;
    bgsDeliveryData.grossweight_unitType = deliveryUnitType;
    bgsDeliveryData.netweight = NetWeight;
    bgsDeliveryData.netweight_unitid = NetWeightUnitID;
    bgsDeliveryData.netweight_unitType = NetWeightUnitType;
    bgsDeliveryData.declaredvalue = Declaredvalue;
    bgsDeliveryData.customer_ref_no = customer_ref_no;
    bgsDeliveryData.dailyrunid = dailyrunid;
    bgsDeliveryData.deliverytype = deliverytype;
    bgsDeliveryData.mawbno = DeliveryMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBData',
        data: '{job: ' + JSON.stringify(bgsDeliveryData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblDeliveryResult").empty();
                var result = job.returnMessage;
                var finalString = "";
                if (result.length > 45) {
                    finalString = result.substring(0, 42) + "....";
                }
                else {
                    finalString = result;
                }
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblDeliveryResult").append(htmlData);

                if (job.retval === "Success") {
                    $('#btnDeliverySaveData').removeClass("disabledbtn");
                    $('#btnDeliverySaveData').addClass("disabledbtn");
                    $('#btnAddNewDelivery').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function searchWMSMigratedJOB_Data(jobType,status)
{
    var dNow = new Date();
    var dd = dNow.getDate();
    var mm = dNow.getMonth() + 1;
    var yyyy = dNow.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    var today = dd + '-' + mm + '-' + yyyy;
    //$('#ddlSubCustomerCity').prop('selectedIndex', 0);
    $("#ddlSearchBranch").prop('selectedIndex', 0);
    $("#ddlSearchBilling").prop('selectedIndex', 0);
    $("#txtSearchJobID").val('');
    //$("#ddlSearchJobType").val(jobType);
    $("#txtJobFromDate").val(today);
    $('#txtToFromDate').val(today);
    //$("#ddlSearchStatus").val(status);
    $('#ddlSearchStatus option:selected').text();
    $("#ddlSearchCommodity").prop('selectedIndex', 0);
    $("#ddlEntryfrom").prop('selectedIndex', 0);
    searchBGSJob_Data(jobType);
}

//Search BGSJob Data
function searchBGSJob_Data(jobType) {
    var PageNum = 1;
    $("#hdnJobTypeWMS").val('');
    var isWMSMigratedJOB = "0";
    var branchid = $('#ddlSearchBranch option:selected').val();
    var billtocustomerid = $('#ddlSearchBilling option:selected').val();
    var jobid = $('#txtSearchJobID').val();
    var jobtype = $("#ddlSearchJobType option:selected").val();
    var jobfromdate = $('#txtJobFromDate').val();
    var jobtodate = $('#txtToFromDate').val();
    var status = $('#ddlSearchStatus option:selected').val();
    var commodityid = $("#ddlSearchCommodity option:selected").val();
    var entryfrom = $("#ddlEntryfrom option:selected").val();
    var PageSize = $("#txtPagination").val();
    var Type = "";
    if ($("#isWMSMigratedJOB").is(":checked")) {
        isWMSMigratedJOB = "1";
    }
    if (jobType === "search") {
        if (jobfromdate === "" || jobfromdate === null || jobfromdate === undefined) {
            alert("Please select Job From date");
            return false;
        }
        if (jobtodate === "" || jobtodate === null || jobtodate === undefined) {
            alert("Please select Job To date");
            return false;
        }
        if (jobtodate === "" || jobtodate === null || jobtodate === undefined) {
            alert("Please select Job To date");
            return false;
        }
    }
    else if (jobType === "WMS") {
        Type = "WMS Pending JOB";
        $("#hdnJobTypeWMS").val('');
        $("#hdnJobTypeWMS").val("WMS");
       // status = $('#ddlSearchStatus option:selected').text();
    }
    else if (jobType === "Route") {
        Type = "Not Assigned in Route";
        $("#hdnJobTypeWMS").val('');
        $("#hdnJobTypeWMS").val("WMS");
        //status = $('#ddlSearchStatus option:selected').text();
    }
   //public BGSCountClass clsJobCount { get; set; }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/searchBGSJobData',
        data: '{branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",jobid:"' + jobid + '",jobtype:"' + jobtype + '",jobfromdate:"' + jobfromdate + '",jobtodate:"' + jobtodate + '",status:"' + status + '",commodityid:"' + commodityid + '",entryfrom:"' + entryfrom + '",isWMSMigratedJOB:"' + isWMSMigratedJOB + '",Type:"' + Type + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {          
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var jobList = JSON.parse(response.d);
                bindBGSJobData(jobList);
            }
            activeAjaxConnections--;
            $(".pageIndex").remove();
            BGSJob_Pegination(jobList.countAll);
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

function bindBGSJobData(jobList) {
 
    if (jobList.jobListData !== null) {
        var ListFinal = jobList.jobListData;
        $("#tbodyJobListData").empty();
        if (ListFinal.length !== 0) {
            for (var r = 0; r < ListFinal.length; r++) {
                var isDeleteEditIconVisible = ListFinal[r].isDeleteEditIconVisible;
                var diasbleIcon = "";
                if (isDeleteEditIconVisible === "0") {
                    diasbleIcon = "disabledbtn";
                }
                var Location = "";
                var vLocation = "";
                vLocation = ListFinal[r].Location.trim();
                if (vLocation.length > 15) {
                    Location = vLocation.substring(0, 10) + "..";
                }
                else {
                    Location = vLocation;
                }
                var Address = "";
                var vAddress = "";
                vAddress = ListFinal[r].Location.trim();
                if (vAddress.length > 15) {
                    Address = vAddress.substring(0, 12) + "..";
                }
                else {
                    Address = vAddress;
                }

                var isViewChallanIconVisible = ListFinal[r].isViewChallanIconVisible;
                if (isViewChallanIconVisible === "1") {
                    viewClickbtn = '<a href="#" class="icoBtn" title="View Challan" onclick="ViewChallanData(' + ListFinal[r].dailyruniacid + ',' + ListFinal[r].jobid + ')"><span class="badge badge_danger"><i class="fa fa-eye"></i></span></a>';
                }
                else {
                    viewClickbtn = '-';
                }



                //<span class="badge badge-danger">' + ListFinal[r].status + '</span>
                var bind1 = "";
                bind1 += '<tr><td>' + viewClickbtn + '</td><td><a href="#" class="icoClose" title="Edit" onclick="BGSJobEdit(' + ListFinal[r].jobid + ',\'' + ListFinal[r].jobtype + '\',\'' + ListFinal[r].jobdate + '\',\'viewJob\')">' + ListFinal[r].jobid + '</a></td><td>' + ListFinal[r].branchname + '</td><td>' + ListFinal[r].customername + '</td><td>' + ListFinal[r].billtocustomer + '</td><td>' + ListFinal[r].jobtype + '</td><td>' + ListFinal[r].jobdate + '</td><td>' + ListFinal[r].status + '</td><td>' + ListFinal[r].routeno + '</td><td>' + ListFinal[r].runDate + '</td><td>' + ListFinal[r].commodityname + '</td><td>' + ListFinal[r].SubCommodity + '</td>';
                bind1 += '<td class="hdndisplay1">' + ListFinal[r].statename + '</td><td class="hdndisplay1">' + ListFinal[r].cityname + '</td><td title="' + vAddress + '">' + Address + '</td><td>' + ListFinal[r].entryFrom + '</td><td class="hdndisplay1">' + ListFinal[r].pincode + '</td><td title="' + vLocation + '">' + Location + '</td>';
                bind1 += '<td class="thDelete"><div class="JobHeaderOption"> <div class="btnDeleteData ' + diasbleIcon + '"><a href="#" class="icoClose" title="Edit" onclick="BGSJobEdit(' + ListFinal[r].jobid + ',\'' + ListFinal[r].jobtype + '\',\'' + ListFinal[r].jobdate + '\',\'Edit\')"><i class="fa fa-pencil"></i></a></div><div class="btnDeleteData ' + diasbleIcon + '"><a href="#" class="icoClose" title="Delete" onclick="bgsJobDeleteChange(' + ListFinal[r].jobid + ')"><i class="fa fa-close"></i></a></div></div></td></tr>';
                $("#tbodyJobListData").append(bind1);
            }
          
            $(".pageIndex").remove();
            BGSJob_Pegination(jobList.countAll);
        }
        else {
            $("#tbodyJobListData").empty();
            var emptyRoute = '<tr> <td colspan="17" valign="bottom" style="text-align: center">No Record Found</td></tr>';
            $("#tbodyJobListData").append(emptyRoute);
        }
    }
}

function BGSJob_Pegination(countAll) {
    $('.pageIndex').remove();
    var NavA = '#OTPNavID1 a';
    var NavAfirst = '#OTPNavID1 a:first';
    $("#topOTPList1").after('<div class="pageIndex" style="display: flex;"><div style="width:450px;"><p><b>&nbsp; Total Record - ' + countAll + '</b></p></div><div class="dataTables_peginate col-sm-10" style="overflow:auto"><ul class="list-inline" style="display: flex !important;" id="OTPNavID1"></ul></div></div>');
    var rowsShown = $("#txtPagination").val().trim();
    var rowsTotal = countAll;
    var numPages = rowsTotal / rowsShown;
    for (i = 0; i < numPages; i++) {
        var pageNum = i + 1;
        $("#OTPNavID1").append('<li class="paginate_button"><a class="page-link" href="#" rel="' + i + '">' + pageNum + '</a></li>');
    }
    $(NavAfirst).addClass('active');
    $(NavA).bind('click', function () {
        $(NavA).removeClass('active');
        // --------- Pagination
        var navID = '#navDiv';
        var PageNum = $(this).html();
        var PageSize = $("#txtPagination").val().trim();
        $(this).addClass('active');
        var currPage = $(this).attr('rel');
        var startItem = currPage * PageSize;
        var endItem = parseFloat(startItem) + parseFloat(PageSize);
        // --------- End Pagination
        var jobType= $("#hdnJobTypeWMS").val('');
        var isWMSMigratedJOB = "0";
        var branchid = $('#ddlSearchBranch option:selected').val();
        var billtocustomerid = $('#ddlSearchBilling option:selected').val();
        var jobid = $('#txtSearchJobID').val();
        var jobtype = $("#ddlSearchJobType option:selected").val();
        var jobfromdate = $('#txtJobFromDate').val();
        var jobtodate = $('#txtToFromDate').val();
        var status = $('#ddlSearchStatus').val();
        var commodityid = $("#ddlSearchCommodity option:selected").val();
        var entryfrom = $("#ddlEntryfrom option:selected").val();
        var Type = "";
        if ($("#isWMSMigratedJOB").is(":checked")) {
            isWMSMigratedJOB = "1";
        }
        else if (jobType === "WMS") {
            Type = "WMS Pending JOB";
            $("#hdnJobTypeWMS").val('');
            $("#hdnJobTypeWMS").val("WMS");
            status = $('#ddlSearchStatus option:selected').text();
        }
        else if (jobType === "Route") {
            Type = "Not Assigned in Route";
            $("#hdnJobTypeWMS").val('');
            $("#hdnJobTypeWMS").val("WMS");
            status = $('#ddlSearchStatus option:selected').text();
        }

        $.ajax({
            type: "POST",
            url: 'BGSjob.aspx/searchBGSJobData',
            data: '{branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",jobid:"' + jobid + '",jobtype:"' + jobtype + '",jobfromdate:"' + jobfromdate + '",jobtodate:"' + jobtodate + '",status:"' + status + '",commodityid:"' + commodityid + '",entryfrom:"' + entryfrom + '",isWMSMigratedJOB:"' + isWMSMigratedJOB + '",Type:"' + Type + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var jobList = JSON.parse(response.d);
                    if (jobList.jobListData !== null) {
                        var ListFinal = jobList.jobListData;
                        $("#tbodyJobListData").empty();
                        if (ListFinal.length !== 0) {
                            for (var r = 0; r < ListFinal.length; r++) {
                                var isDeleteEditIconVisible = ListFinal[r].isDeleteEditIconVisible;
                                var diasbleIcon = "";
                                if (isDeleteEditIconVisible === "0") {
                                    diasbleIcon = "disabledbtn";
                                }
                                var Location = "";
                                var vLocation = "";
                                vLocation = ListFinal[r].Location.trim();
                                if (vLocation.length > 15) {
                                    Location = vLocation.substring(0, 10) + "..";
                                }
                                else {
                                    Location = vLocation;
                                }

                                var Address = "";
                                var vAddress = "";
                                vAddress = ListFinal[r].Location.trim();
                                if (vAddress.length > 15) {
                                    Address = vAddress.substring(0, 12) + "..";
                                }
                                else {
                                    Address = vAddress;
                                }
                                var isViewChallanIconVisible = ListFinal[r].isViewChallanIconVisible;
                                if (isViewChallanIconVisible === "1") {
                                    viewClickbtn = '<a href="#" class="icoBtn" title="View Challan" onclick="ViewChallanData(' + ListFinal[r].dailyruniacid + ',' + ListFinal[r].jobid + ')"><span class="badge badge_danger"><i class="fa fa-eye"></i></span></a>';
                                }
                                else {
                                    viewClickbtn = '-';
                                }
                                //<span class="badge badge-danger">' + ListFinal[r].status + '</span>
                                var bind1 = "";
                                bind1 += '<tr><td>' + viewClickbtn + '</td><td><a href="#" class="icoClose" title="Edit" onclick="BGSJobEdit(' + ListFinal[r].jobid + ',\'' + ListFinal[r].jobtype + '\',\'' + ListFinal[r].jobdate + '\',\'viewJob\')">' + ListFinal[r].jobid + '</a></td><td>' + ListFinal[r].branchname + '</td><td>' + ListFinal[r].customername + '</td><td>' + ListFinal[r].billtocustomer + '</td><td>' + ListFinal[r].jobtype + '</td><td>' + ListFinal[r].jobdate + '</td><td>' + ListFinal[r].status + '</td><td>' + ListFinal[r].routeno + '</td><td>' + ListFinal[r].runDate + '</td><td>' + ListFinal[r].commodityname + '</td><td>' + ListFinal[r].SubCommodity + '</td>';
                                bind1 += '<td class="hdndisplay1">' + ListFinal[r].statename + '</td><td class="hdndisplay1">' + ListFinal[r].cityname + '</td><td title="' + vAddress + '">' + Address + '</td><td class="hdndisplay1">' + ListFinal[r].pincode + '</td><td title="' + vLocation + '">' + Location + '</td>';
                                bind1 += '<td class="thDelete"><div class="JobHeaderOption"> <div class="btnDeleteData ' + diasbleIcon + '"><a href="#" class="icoClose" title="Edit" onclick="BGSJobEdit(' + ListFinal[r].jobid + ',\'' + ListFinal[r].jobtype + '\',\'' + ListFinal[r].jobdate + '\',\'Edit\')"><i class="fa fa-pencil"></i></a></div><div class="btnDeleteData ' + diasbleIcon + '"><a href="#" class="icoClose" title="Delete" onclick="bgsJobDeleteChange(' + ListFinal[r].jobid + ')"><i class="fa fa-close"></i></a></div></div></td></tr>';
                                $("#tbodyJobListData").append(bind1);
                            }
                        }
                        else {
                            $("#tbodyJobListData").empty();
                            var emptyRoute = '<tr> <td colspan="17" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                            $("#tbodyJobListData").append(emptyRoute);
                        }
                    }
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });

    });
}

function bgsJobDeleteChange(jobid) {
    if (confirm("Are you sure you want to delete this?")) {
        $.ajax({
            type: "POST",
            url: 'BGSjob.aspx/deleteBGSJobData',
            data: '{jobid:"' + jobid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var result = JSON.parse(response.d);
                    alert(result);
                    searchBGSJob_Data("search");
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
    }
    else {

        return false;
    }

}

function BGSJobEdit(jobid, jobtype, runDate, jobData) {
    var confrmation = "";
    if (jobData === "viewJob") {
        confrmation = "Are you sure you want to View this?";
    }
    else {
        confrmation = "Are you sure you want to Edit this?";
    }
    if (confirm(confrmation)) {
        resetPickupData();
        resetDeliveryData();
        resetTransferData();
        $("#txtUpdateJobMode").val('');
        $("#txtUpdateJobMode").val('True');
        $('a#nav-item').removeClass("active");
        $('a#nav-item').removeClass("disabledbtn");
        $("#txtBGSJOBID").val('');
        $("#txtBGSJOBID").val(jobid);
        if (jobData === "viewJob") {
            $('#btnPickupSaveData').removeClass("disabledbtn");
            $('#btnPickupSaveData').addClass("disabledbtn");
            $('#btnDeliverySaveData').removeClass("disabledbtn");
            $('#btnDeliverySaveData').addClass("disabledbtn");
            $("#modelHeader").text('');
            var jobText1 = "View Job ID : " + jobid;
            $("#modelHeader").text(jobText1);
        }
        else {
            $('#btnPickupSaveData').removeClass("disabledbtn");
            $('#btnDeliverySaveData').removeClass("disabledbtn");
            $('#btnTransferSaveData').removeClass("disabledbtn");
            $("#modelHeader").text('');
            var jobText2 = "Edit Job ID : " + jobid;
            $("#modelHeader").text(jobText2);
        }
        $.ajax({
            type: "POST",
            url: 'BGSjob.aspx/GetBGSJobDataForUpdate',
            data: '{jobid:"' + jobid + '",runDate:"' + runDate + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    //var jobtypes = str.toUpperCase();
                    var result = JSON.parse(response.d);
                    var branchid = result.branchid;
                    var customerid = result.customerid;
                    var billtocustomerid = result.billtocustomerid;
                    var stateid = result.stateid;
                    var cityid = result.cityid;
                    var locationid = result.locationid;
                    var address = result.address;
                    var pincode = result.pincode;
                    var jobdate = result.jobdate;
                    var dailyrunid = result.dailyrunid;
                    var customer_ref_no = result.customer_ref_no;
                    var commodityid = result.commodityid;
                    var subcommodityid = result.subcommodityid;
                    var qty = result.qty;
                    var QtyTypeID = result.QtyTypeID;
                    var grossweight = result.grossweight;
                    var grossweight_unitid = result.grossweight_unitid;
                    var netweight = result.netweight;
                    var netweight_unitid = result.netweight_unitid;
                    var deliverytype = result.deliverytype;
                    var tobranchid = result.tobranchid;
                    var mawbno = result.mawbno;

                    var cityList = result.cityL;
                    $("#ddlPickupCity").empty();
                    $("#ddlDeliveryCity").empty();
                    if (cityList.length !== 0 || cityList !== null) {
                        var options1 = "<option value=''>--Select--</option>";
                        $("#ddlPickupCity").append(options1);
                        $("#ddlDeliveryCity").append(options1);
                        for (var c = 0; c < cityList.length; c++) {
                            var bill3 = "";
                            bill3 = '<option value=' + cityList[c].cityid + '>' + cityList[c].cityname + '</option>';
                            $("#ddlDeliveryCity").append(bill3);
                            $("#ddlPickupCity").append(bill3);
                        }
                    }
                    else {
                        var options001 = "<option value=''>--Select--</option>";
                        $("#ddlDeliveryCity").append(options001);
                        $("#ddlPickupCity").append(options001);
                    }
                    
                    var locationList = result.locationL;
                    $("#ddlPickupLocation").empty();
                    $("#ddlDeliveryLocation").empty();

                    //--SubCommodity List
                    var subCommodityList = result.subCommodityL;
                    $("#ddlDeliverySubCommodity").empty();
                    $("#ddlTransferSubCommodity").empty();
                    if (subCommodityList.length !== 0 || subCommodityList !== null) {
                        var options2 = "<option value=''>--Select--</option>";
                        $("#ddlDeliverySubCommodity").append(options2);
                        $("#ddlTransferSubCommodity").append(options2);
                        for (var f = 0; f < subCommodityList.length; f++) {
                            var bill6 = '<option value=' + subCommodityList[f].commodityid + '>' + subCommodityList[f].commodityname + '</option>';
                            $("#ddlDeliverySubCommodity").append(bill6);
                            $("#ddlTransferSubCommodity").append(bill6);
                        }
                    }
                    else {
                        var options02 = "<option value=''>--Select--</option>";
                        $("#ddlDeliverySubCommodity").append(options02);
                        $("#ddlTransferSubCommodity").append(options02);
                    }

                    //--- Quantity Type List
                    var qtyList = result.qtyList;
                    $("#ddlDeliveryQtyType").empty();
                    $("#ddlTransferQtyType").empty();
                    if (qtyList.length !== 0 || qtyList !== null) {
                        var options3 = "<option value=''>--Select--</option>";
                        $("#ddlDeliveryQtyType").append(options3);
                        $("#ddlTransferQtyType").append(options3);
                        for (var i = 0; i < qtyList.length; i++) {
                            var bill03 = "";
                            bill03 = '<option value=' + qtyList[i].typeid + '>' + qtyList[i].type + '</option>';
                            $("#ddlDeliveryQtyType").append(bill03);
                            $("#ddlTransferQtyType").append(bill03);
                        }
                    }
                    else {
                        var options03 = "<option value=''>--Select--</option>";
                        $("#ddlDeliveryQtyType").append(options03);
                        $("#ddlTransferQtyType").append(options03);
                    }
                    if (deliverytype === "WINDOW") {
                        $("#ddlDeliveryRoute").hide();
                        $("#lblDeliveryRoute").hide();
                        $('#chkWindow').prop('checked', true);
                    }
                    else if (deliverytype === "DOOR TO DOOR") {
                        $("#ddlDeliveryRoute").show();
                        $("#lblDeliveryRoute").show();
                        $('#chkDoor').prop('checked', true);
                    }
                    var routeList = result.rtList;
                    if (jobtype === "PICKUP") {
                        $("#ddlPickupRoute").empty();
                        if (routeList.length !== 0 || routeList !== null) {
                            var options5 = "<option value=''>--Select--</option>";
                            $("#ddlPickupRoute").append(options5);
                            for (var re = 0; re < routeList.length; re++) {
                                var bill05 = "";
                                bill05 = '<option value=' + routeList[re].dailyrunid + '>' + routeList[re].routeno + '</option>';
                                $("#ddlPickupRoute").append(bill05);
                            }
                            $("#ddlPickupRoute").val(dailyrunid);
                        }
                        else {
                            $("#ddlPickupRoute").empty();
                            var options01 = "<option value=''>--Select--</option>";
                            $("#ddlPickupRoute").append(options01);
                        }
                        if (locationList.length !== 0 || locationList !== null) {
                            var opt1 = "<option value=''>--Select--</option>";
                            $("#ddlPickupLocation").append(opt1);
                            $("#ddlDeliveryLocation").append(opt1);
                            for (var e = 0; e < locationList.length; e++) {
                                var bill5 = "";
                                bill5 = '<option value=' + locationList[e].locationId + '>' + locationList[e].locationName + '</option>';
                                $("#ddlPickupLocation").append(bill5);
                            }
                            $("#ddlPickupLocation").val(locationid);
                        }
                        else {
                            var options002 = "<option value=''>--Select--</option>";
                            $("#ddlPickupLocation").append(options002);
                        }
                        $("#txtAddJobMode").val('');
                        $("#txtAddJobMode").val("PICKUP");
                        $('a#nav_One').removeClass("active");
                        $('a#nav_Two').removeClass("active");
                        $('a#nav_Three').removeClass("active");
                        $('a#nav_One').addClass("active");
                        $('a#nav_Two').addClass("disabledbtn");
                        $('a#nav_Three').addClass("disabledbtn");
                        //Tab Body Data -----------------
                        $("#nav_pickup").removeClass("show");
                        $("#nav_pickup").removeClass("active");
                        $("#nav_Delivery").removeClass("show");
                        $("#nav_Delivery").removeClass("active");
                        $("#nav_Transfer").removeClass("show");
                        $("#nav_Transfer").removeClass("active");
                        $("#nav_pickup").addClass("show");
                        $("#nav_pickup").addClass("active");
                        $("#btnAddNewPickup").removeClass("disabledbtn");
                        $("#btnAddNewPickup").addClass("disabledbtn");
                        $("#ddlPickupBranch").val(branchid);
                        $("#ddlPickupCustomer").val(customerid);
                        $("#ddlPickupBilling").val(billtocustomerid);
                        $("#ddlPickupState").val(stateid);
                        $("#ddlPickupCity").val(cityid);
                        $("#txtPickupAddress").val(address);
                        $("#txtPickupPincode").val(pincode);
                        $("#txtPickupDate").val(jobdate);
                        $("#txtPickupCustomerRef").val(customer_ref_no);
                        $("#txtPickupMOBNo").val(mawbno);
                    }
                    else if (jobtype === "DELIVERY") {
                        $("#ddlDeliveryRoute").empty();
                        if (routeList.length !== 0) {
                            var optionsa5 = "<option value=''>--Select--</option>";
                            $("#ddlDeliveryRoute").append(optionsa5);
                            for (var rte = 0; rte < routeList.length; rte++) {
                                var billa5 = "";
                                billa5 = '<option value=' + routeList[rte].dailyrunid + '>' + routeList[rte].routeno + '</option>';
                                $("#ddlDeliveryRoute").append(billa5);
                            }
                            $("#ddlDeliveryRoute").val(dailyrunid);
                        }
                        else {
                            $("#ddlDeliveryRoute").empty();
                            var optionss1 = "<option value=''>--Select--</option>";
                            $("#ddlDeliveryRoute").append(optionss1);
                        }
                        if (locationList.length !== 0) {
                            var optSelect = "<option value=''>--Select--</option>";
                            $("#ddlDeliveryLocation").append(optSelect);
                            for (var loc = 0; loc < locationList.length; loc++) {
                                var billd = "";
                                billd = '<option value=' + locationList[loc].locationId + '>' + locationList[loc].locationName + '</option>';
                                $("#ddlDeliveryLocation").append(billd);
                            }
                            $("#ddlDeliveryLocation").val(locationid);
                        }
                        else {
                            var options0d = "<option value=''>NA</option>";
                            $("#ddlDeliveryLocation").append(options0d).attr('disabled', 'disabled');
                        }
                        $("#btnaddcustomer").removeClass("disabledbtn");
                        $("#btnaddcustomer").addClass("disabledbtn");
                        $("#txtAddJobMode").val('');
                        $("#txtAddJobMode").val("DELIVERY");
                        $('a#nav_One').removeClass("active");
                        $('a#nav_Two').removeClass("active");
                        $('a#nav_Three').removeClass("active");
                        $('a#nav_Two').addClass("active");
                        $('a#nav_One').addClass("disabledbtn");
                        $('a#nav_Three').addClass("disabledbtn");
                        //Tab Body Data-----------
                        $("#nav_pickup").removeClass("show");
                        $("#nav_pickup").removeClass("active");
                        $("#nav_Delivery").removeClass("show");
                        $("#nav_Delivery").removeClass("active");
                        $("#nav_Transfer").removeClass("show");
                        $("#nav_Transfer").removeClass("active");
                        $("#nav_Delivery").addClass("show");
                        $("#nav_Delivery").addClass("active");
                        $("#btnAddNewDelivery").removeClass("disabledbtn");
                        $("#btnAddNewDelivery").addClass("disabledbtn");
                        
                        $("#ddlDeliveryBranch").val(branchid);
                        $("#ddlDeliveryCommodity").val(commodityid);
                        $("#ddlDeliverySubCommodity").val(subcommodityid);
                        $("#ddlDeliveryCustomer").val(customerid);
                        $("#ddlDeliveryBilling").val(billtocustomerid);
                        $("#ddlDeliveryState").val(stateid);
                        $("#ddlDeliveryCity").val(cityid);
                        $("#ddlDeliveryQtyType").val(QtyTypeID);
                        $("#txtDeliveryGrossWeight").val(grossweight);
                        $("#ddlDelivedryUnit").val(grossweight_unitid);
                        $("#txtDeliveryQTY").val(qty);
                        $("#txtDeliveryPincode").val(pincode);
                        $("#txtNetWeight").val(netweight);
                        $("#ddlNetUnit").val(netweight_unitid);
                        $("#txtDeliveryAddress").val(address);
                        $("#txtDeliveryDate").val(jobdate);
                        $("#txtDeliveryCustomerRef").val(customer_ref_no);
                        $("#txtDeliveryMOBNo").val(mawbno);
                       

                    }
                    else if (jobtype === "Transfer") {
                        $("#ddlTransferRoute").empty();
                        if (routeList.length !== 0) {
                            var optionsa05 = "<option value=''>--Select--</option>";
                            $("#ddlTransferRoute").append(optionsa05);
                            for (var rte1 = 0; rte1 < routeList.length; rte1++) {
                                var billa05 = "";
                                billa05 = '<option value=' + routeList[rte1].dailyrunid + '>' + routeList[rte1].routeno + '</option>';
                                $("#ddlTransferRoute").append(billa05);
                            }
                            $("#ddlTransferRoute").val(dailyrunid);
                        }
                        else {
                            $("#ddlTransferRoute").empty();
                            var optionss01 = "<option value=''>--Select--</option>";
                            $("#ddlTransferRoute").append(optionss01);
                        }
                        $("#txtAddJobMode").val('');
                        $("#txtAddJobMode").val("TRANSFER");
                        $('a#nav_One').removeClass("active");
                        $('a#nav_Two').removeClass("active");
                        $('a#nav_Three').removeClass("active");
                        $('a#nav_Three').removeClass("disabledbtn");
                        $('a#nav_One').addClass("disabledbtn");
                        $('a#nav_Two').addClass("disabledbtn");
                        $('a#nav_Three').addClass("active");
                        //Tab Body Data-----------
                        $("#nav_pickup").removeClass("show");
                        $("#nav_pickup").removeClass("active");
                        $("#nav_Delivery").removeClass("show");
                        $("#nav_Delivery").removeClass("active");
                        $("#nav_Transfer").removeClass("show");
                        $("#nav_Transfer").removeClass("active");
                        $("#nav_Transfer").addClass("show");
                        $("#nav_Transfer").addClass("active");
                        $("#btnAddNewTransfer").removeClass("disabledbtn");
                        $("#btnAddNewTransfer").addClass("disabledbtn");

                        $("#ddlTransferFromBranch").val(branchid);
                        $("#ddlTransferToBranch").val(tobranchid);
                        $("#ddlTransferCommodity").val(commodityid);
                        $("#ddlTransferSubCommodity").val(subcommodityid);
                        $("#ddlTransferBilling").val(billtocustomerid);
                        $("#ddlTransferCustomer").val(customerid);
                        $("#ddlTransferQtyType").val(QtyTypeID);
                        $("#txtTransferGrossWeight").val(grossweight);
                        $("#ddlTransferUnit").val(grossweight_unitid);
                        $("#txtTransferQTY").val(qty);
                        $("#txtTransferNetWeight").val(netweight);
                        $("#ddlTransferNetUnit").val(netweight_unitid);
                        $("#txtTransferDate").val(jobdate);
                        $("#txtTransferCustomerRef").val(customer_ref_no);
                        $("#txtTransferMOBNo").val(mawbno);
                        
                    }
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
        $("#ModelAddJob").addClass("md-show");
    }
    else {

        return false;
    }
}
//$("#btnaddjob").click(function () {
//    debugger;
//    $("#ddlDeliveryLocation").val("");
//    var options0d = "<option value=''>--Select--</option>";
//    $("#ddlDeliveryLocation").append(options0d);
//});
function ResetModelData() {
    $("#txtAddJobMode").val('');
    $("#txtUpdateJobMode").val('');
    $("#txtBGSJOBID").val('');
    $('a#nav_One').removeClass("active");
    $('a#nav_Two').removeClass("active");
    $("#nav_One").removeClass("disabledbtn");
    $("#nav_Two").removeClass("disabledbtn");
    //Tab Body
    $("#nav_pickup").removeClass("show");
    $("#nav_pickup").removeClass("active");
    $("#nav_Delivery").removeClass("show");
    $("#nav_Delivery").removeClass("active");
    $("#btnAddNewPickup").removeClass("disabledbtn");
    $("#btnAddNewDelivery").removeClass("disabledbtn");
    $("#btnAddNewPickup").addClass("disabledbtn");
    $("#btnAddNewDelivery").addClass("disabledbtn");

    $('a#nav_One').addClass("active");
    $('a#nav_One').addClass("Show");
    $("#nav_pickup").addClass("show");
    $("#nav_pickup").addClass("active");
}


function submitPickupDataUpdate() {
    var jobid = $("#txtBGSJOBID").val();
    var branchID = $('#ddlPickupBranch option:selected').val();
    var customerID = $('#ddlPickupCustomer option:selected').val();
    var customerName = $('#ddlPickupCustomer option:selected').text();
    var billtocustomerid = $('#ddlPickupCustomer option:selected').val();
    var billtocustomername = $('#ddlPickupCustomer option:selected').text();
    var stateID = $("#ddlPickupState option:selected").val();
    var cityid = $("#ddlPickupCity option:selected").val();
    var pickupCity = $("#ddlPickupCity option:selected").text();
    var locationid = $('#ddlPickupLocation option:selected').val();
    var address = $("#txtPickupAddress").val();
    var pincode = $("#txtPickupPincode").val();
    var pickupDate = $("#txtPickupDate").val();
    var dailyrunid = $('#ddlPickupRoute option:selected').val();
    var customer_ref_no = $("#txtPickupCustomerRef").val();
    var PickupMOBNo = $("#txtPickupMOBNo").val();
    if (locationid === null || locationid === "") {
        locationid = "0";
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (branchID === "" || branchID === null || branchID === undefined) {
        alert("Please select pickup branch");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select pickup customer");
        return false;
    }
    if (billtocustomerid === "" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select pickup billing customer");
        return false;
    }
    if (stateID === "" || stateID === null || stateID === undefined) {
        alert("Please select pickup state");
        return false;
    }
    if (cityid === "" || cityid === null || cityid === undefined) {
        alert("Please select pickup city");
        return false;
    }
    if (address === "" || address === null || address === undefined) {
        alert("Please Enter address");
        return false;
    }
    if (pincode === "" || pincode === null || address === undefined) {
        alert("Please Enter pickup pincode");
        return false;
    }
    if (pickupDate === "" || pickupDate === null || pickupDate === undefined) {
        alert("Please Enter pickup date");
        return false;
    }
    var bgsPickup = {};
    bgsPickup.jobid = jobid;
    bgsPickup.branchid = branchID;
    bgsPickup.customerid = customerID;
    bgsPickup.customername = customerName;
    bgsPickup.billtocustomerid = billtocustomerid;
    bgsPickup.billtocustomername = billtocustomername;
    bgsPickup.stateid = stateID;
    bgsPickup.cityid = cityid;
    bgsPickup.locationid = locationid;
    bgsPickup.commodityid = 0;
    bgsPickup.subcommodityid = 0;
    bgsPickup.jobtype = "PICKUP";
    bgsPickup.jobdate = pickupDate;
    bgsPickup.address = address;
    bgsPickup.pincode = pincode;
    bgsPickup.qty = 0;
    bgsPickup.grossweight = "";
    bgsPickup.grossweight_unitid = 0;
    bgsPickup.grossweight_unitType = "";
    bgsPickup.netweight = "";
    bgsPickup.netweight_unitid = 0;
    bgsPickup.netweight_unitType = "";
    bgsPickup.declaredvalue = "";
    bgsPickup.customer_ref_no = customer_ref_no;
    bgsPickup.dailyrunid = dailyrunid;
    bgsPickup.mawbno = PickupMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBDataUpdate',
        data: '{job: ' + JSON.stringify(bgsPickup) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblPickupResult").empty();
                var result = job.returnMessage;
                var finalString = "";
                if (result.length > 45 && result !== null) {
                    finalString = result.substring(0, 42) + "....";
                }
                else {
                    finalString = result;
                }
                //var finalString = result.substring(0, 42) + "....";
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblPickupResult").append(htmlData);

                if (job.retval === "Success") {
                    $('#btnPickupSaveData').removeClass("disabledbtn");
                    $('#btnPickupSaveData').addClass("disabledbtn");
                    $('#btnAddNewPickup').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function submitDeliveryDataUpdate() {
    var jobid = $("#txtBGSJOBID").val();
    var branchID = $('#ddlDeliveryBranch option:selected').val();
    var customerID = $('#ddlDeliveryCustomer option:selected').val();
    var customerName = $('#ddlDeliveryCustomer option:selected').text();
    var billtocustomerid = $('#ddlDeliveryBilling option:selected').val();
    var billtocustomername = $('#ddlDeliveryBilling option:selected').text();
    var stateID = $("#ddlDeliveryState option:selected").val();
    var cityid = $("#ddlDeliveryCity option:selected").val();
    var DeliveryCity = $("#ddlDeliveryCity option:selected").text();
    var locationid = $('#ddlDeliveryLocation option:selected').val();
    var address = $("#txtDeliveryAddress").val();
    var pincode = $("#txtDeliveryPincode").val();
    var deliveryDate = $("#txtDeliveryDate").val();
    var dailyrunid = $('#ddlDeliveryRoute option:selected').val();
    var customer_ref_no = $("#txtDeliveryCustomerRef").val();
    var DeliveryCommodity = $('#ddlDeliveryCommodity option:selected').val();
    var DeliverySubCommodity = $('#ddlDeliverySubCommodity option:selected').val();
    var QTY = $('#txtDeliveryQTY').val();
    var QtyTypeID = $('#ddlDeliveryQtyType option:selected').val();
    var grossweight = $('#txtDeliveryGrossWeight').val();
    var deliveryUnitID = $('#ddlDelivedryUnit option:selected').val();
    var deliveryUnitType = $('#ddlDelivedryUnit option:selected').text();
    var NetWeight = $('#txtNetWeight').val();
    var NetWeightUnitID = $('#ddlNetUnit option:selected').val();
    var NetWeightUnitType = $('#ddlNetUnit option:selected').text();
    var Declaredvalue = $("#txtDeliverydeclaredvalue").val();
    var deliverytype = $("input[type='radio'][name='chkDeliveryType']:checked").val();
    var DeliveryMOBNo = $("#txtDeliveryMOBNo").val();
    if (branchID === "" || branchID === null || branchID === undefined) {
        alert("Please select Delivery branch");
        return false;
    }
    if (locationid === null || locationid === "" || locationid==="NA") {
        locationid = "0";
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (DeliveryCommodity === "" || DeliveryCommodity === null || DeliveryCommodity === undefined) {
        alert("Please select Delivery Commodity");
        return false;
    }
    if (DeliverySubCommodity === "" || DeliverySubCommodity === null || DeliverySubCommodity === undefined) {
        alert("Please select Delivery SubCommodity");
        return false;
    }
    if (billtocustomerid === "" || billtocustomerid === "0" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select billing Customer");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select Delivery Customer");
        return false;
    }
    if (stateID === "" || stateID === null || stateID === undefined) {
        alert("Please select Delivery State");
        return false;
    }
    if (cityid === "" || cityid === null || cityid === undefined) {
        alert("Please select Delivery City");
        return false;
    }
    if (pincode === "" || pincode === null || address === undefined) {
        alert("Please Enter Delivery Pincode");
        return false;
    }
    if (QTY === "" || QTY === null || QTY === undefined) {
        alert("Please enter Delivery QTY.");
        return false;
    }
    if (QtyTypeID === "" || QtyTypeID === null || QtyTypeID === undefined) {
        alert("Please select Delivery QTY Type");
        return false;
    }
    if (grossweight === "" || grossweight === null || grossweight === undefined) {
        alert("Please Enter Delivery Gross Weight");
        return false;
    }
    if (deliveryUnitID === "" || deliveryUnitID === null || deliveryUnitID === undefined) {
        alert("Please select Delivery Unit");
        return false;
    }
    if (NetWeight === "" || NetWeight === null || NetWeight === undefined) {
        alert("Please Enter Delivery net Weight");
        return false;
    }
    if (NetWeightUnitID === "" || NetWeightUnitID === null || NetWeightUnitID === undefined) {
        alert("Please Select Delivery NetWeight Unit");
        return false;
    }
    if (address === "" || address === null || address === undefined) {
        alert("Please Enter Delivery Address");
        return false;
    }
    if (deliveryDate === "" || deliveryDate === null || deliveryDate === undefined) {
        alert("Please Enter Delivery Date");
        return false;
    }
    if (deliverytype === "" || deliverytype === null || deliverytype === undefined) {
        alert("Please Select Delivery Type");
        return false;
    }
    var bgsDeliveryData = {};
    bgsDeliveryData.jobid = jobid;
    bgsDeliveryData.branchid = branchID;
    bgsDeliveryData.customerid = customerID;
    bgsDeliveryData.customername = customerName;
    bgsDeliveryData.billtocustomerid = billtocustomerid;
    bgsDeliveryData.billtocustomername = billtocustomername;
    bgsDeliveryData.stateid = stateID;
    bgsDeliveryData.cityid = cityid;
    bgsDeliveryData.locationid = locationid;
    bgsDeliveryData.commodityid = DeliveryCommodity;
    bgsDeliveryData.subcommodityid = DeliverySubCommodity;
    bgsDeliveryData.jobtype = "DELIVERY";
    bgsDeliveryData.jobdate = deliveryDate;
    bgsDeliveryData.address = address;
    bgsDeliveryData.pincode = pincode;
    bgsDeliveryData.qty = QTY;
    bgsDeliveryData.QtyTypeID = QtyTypeID;
    bgsDeliveryData.grossweight = grossweight;
    bgsDeliveryData.grossweight_unitid = deliveryUnitID;
    bgsDeliveryData.grossweight_unitType = deliveryUnitType;
    bgsDeliveryData.netweight = NetWeight;
    bgsDeliveryData.netweight_unitid = NetWeightUnitID;
    bgsDeliveryData.netweight_unitType = NetWeightUnitType;
    bgsDeliveryData.declaredvalue = Declaredvalue;
    bgsDeliveryData.customer_ref_no = customer_ref_no;
    bgsDeliveryData.dailyrunid = dailyrunid;
    bgsDeliveryData.deliverytype = deliverytype;
    bgsDeliveryData.mawbno = DeliveryMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBDataUpdate',
        data: '{job: ' + JSON.stringify(bgsDeliveryData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblDeliveryResult").empty();
                var result = job.returnMessage;
                var finalString = "";
                if (result.length > 45 && result !== null) {
                    finalString = result.substring(0, 42) + "....";
                }
                else {
                    finalString = result;
                }
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblDeliveryResult").append(htmlData);
                if (job.retval === "Success") {
                    $('#btnDeliverySaveData').removeClass("disabledbtn");
                    $('#btnDeliverySaveData').addClass("disabledbtn");
                    $('#btnAddNewDelivery').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


$("#ddlDelivedryUnit").change(function () {
    var deliveryUnit = $(this).val();
    $("#ddlNetUnit").val(deliveryUnit);
});

$("#ddCustomerAdd").change(function () {
    //$('#ddlSubCustomerCity').prop('selectedIndex', 0);
    BindSubCustomerData();
});

function BindSubCustomerData() {
    var customerid = $('#ddCustomerAdd option:selected').val();
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/bindBGSSubCustomerData',
        data: '{customerid:"' + customerid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var results = JSON.parse(response.d);
            var subCustomerList = results.subCustomerL;
            $("#tbodySubcustomerData").empty();
            if (subCustomerList.length !== 0) {
                for (var r = 0; r < subCustomerList.length; r++) {
                    var bind12 = "";
                    bind12 += '<tr><td class="hdndisplay1">' + subCustomerList[r].customerid + '</td><td>' + subCustomerList[r].customerName + '</td><td class="hdndisplay1">' + subCustomerList[r].subcustomerid + '</td><td>' + subCustomerList[r].subcustomername + '</td><td>' + subCustomerList[r].address + '</td><td class="hdndisplay1">' + subCustomerList[r].stateid + '</td><td>' + subCustomerList[r].statename + '</td><td class="hdndisplay1">' + subCustomerList[r].cityid + '</td><td>' + subCustomerList[r].cityname + '</td><td>' + subCustomerList[r].pincode + '</td><td>' + subCustomerList[r].contactperson + '</td><td>' + subCustomerList[r].contactno + '</td>';
                    bind12 += '<td class="thOTP"><div class="StopHeaderOption"> <div class="btnDeleteData"><a href="#" class="icoClose" title="Edit" onclick="editSubcustomer(this)"><i class="fa fa-pencil"></i></a></div><div class="btnDeleteData"><a href="#" class="icoClose" onclick="deleteSubcustomer(this)" title="Delete/Replace"><i class="fa fa-close"></i></a></div></div></td></tr>';
                    $("#tbodySubcustomerData").append(bind12);
                }
            }
            else {
                $("#tbodySubcustomerData").empty();
            }

            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function bindBGSSubCustomerData(type) {
    var customerid = "";
    if (type === "pickup") {
        customerid = $('#ddlPickupCustomer option:selected').val();
    }
    if (type === "delivery") {
        customerid = $('#ddlDeliveryCustomer option:selected').val();
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/bindBGSSubCustomerData',
        data: '{customerid:"' + customerid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var results = JSON.parse(response.d);
            var StateList = results.StateL;
            var customerList = results.customerL;
            var subCustomerList = results.subCustomerL;
            $("#tbodySubcustomerData").empty();
            $("#ddCustomerAdd").empty();
            $("#ddlDeliveryCustomer").empty();
            $("#ddlSubCustomerState").empty();
            $('#ddlSubCustomerCity').prop('selectedIndex', 0);
            $('#ddlDeliveryState').prop('selectedIndex', 0);
            $('#ddlDeliveryCity').prop('selectedIndex', 0);
            $('#ddlDeliveryLocation').prop('selectedIndex', 0);
            $("#ddlPickupCustomer").empty();
            $('#ddlPickupState').prop('selectedIndex', 0);
            $('#ddlPickupCity').prop('selectedIndex', 0);
            $('#ddlPickupLocation').prop('selectedIndex', 0);
            if (StateList.length !== 0) {
                var options2 = "<option value=''>--Select--</option>";
                $("#ddlSubCustomerState").append(options2);
                for (var b = 0; b < StateList.length; b++) {
                    var bill2 = "";
                    bill2 = '<option value=' + StateList[b].stateid + '>' + StateList[b].statename + '</option>';
                    $("#ddlSubCustomerState").append(bill2);
                }
            }
            if (customerList.length !== 0) {
                var options4 = "<option value=''>--Select--</option>";
                $("#ddCustomerAdd").append(options4);
                $("#ddlDeliveryCustomer").append(options4);
                $("#ddlPickupCustomer").append(options4);
                for (var d = 0; d < customerList.length; d++) {
                    var bill4 = "";
                    bill4 = '<option value=' + customerList[d].customerid + '>' + customerList[d].customername + '</option>';
                    $("#ddCustomerAdd").append(bill4);
                    $("#ddlDeliveryCustomer").append(bill4);
                    $("#ddlPickupCustomer").append(bill4);
                }
            }
            if (subCustomerList.length !== 0) {
                for (var r = 0; r < subCustomerList.length; r++) {
                    var bind12 = "";
                    bind12 += '<tr><td class="hdndisplay1">' + subCustomerList[r].customerid + '</td><td>' + subCustomerList[r].customerName + '</td><td class="hdndisplay1">' + subCustomerList[r].subcustomerid + '</td><td>' + subCustomerList[r].subcustomername + '</td><td>' + subCustomerList[r].address + '</td><td class="hdndisplay1">' + subCustomerList[r].stateid + '</td><td>' + subCustomerList[r].statename + '</td><td class="hdndisplay1">' + subCustomerList[r].cityid + '</td><td>' + subCustomerList[r].cityname + '</td><td>' + subCustomerList[r].pincode + '</td><td>' + subCustomerList[r].contactperson + '</td><td>' + subCustomerList[r].contactno + '</td>';
                    bind12 += '<td class="thOTP"><div class="StopHeaderOption"> <div class="btnDeleteData"><a href="#" class="icoClose" title="Edit" onclick="editSubcustomer(this)"><i class="fa fa-pencil"></i></a></div><div class="btnDeleteData"><a href="#" class="icoClose" onclick="deleteSubcustomer(this)" title="Delete/Replace"><i class="fa fa-close"></i></a></div></div></td></tr>';
                    $("#tbodySubcustomerData").append(bind12);
                }
            }
            else {
                $("#tbodySubcustomerData").empty();
                //var emptyRoute = '<tr> <td colspan="12" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                //$("#tbodySubcustomerData").append(emptyRoute);
            }

            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}
function resetSubCustomerData() {
    $("#txtCustomerName").val('');
    $("#txtCustomerAddress").val('');
    $('#ddCustomerAdd').prop('selectedIndex', 0);
    $("#txtSubCustomerName").val('');
    $("#txtSubCustomerAdd").val('');
    $("#txtSubCustomerPincode").val('');
    $("#txtSubCustomerPerosn").val('');
    $("#txtSubCustomerPhone").val('');
    $("#hdnSubcustomerid").val('');
    $('#ddlSubCustomerState').prop('selectedIndex', 0);
    $('#ddlSubCustomerCity').prop('selectedIndex', 0);

    $("a.addSubCustomerData").removeClass("disabledbtn");
    $("a.addSubCustomerDataReset").removeClass("disabledbtn");
    $("a.addSubCustomerDataReset").addClass("disabledbtn");

}
$("#ddlSubCustomerState").change(function () {
    $('#ddlSubCustomerCity').prop('selectedIndex', 0);
    var stateID = $('#ddlSubCustomerState option:selected').val();
    var cityid = "";
    BindSubCustomerCity(stateID, cityid);
});
function BindSubCustomerCity(stateID, cityid) {

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetBGSCityData',
        data: '{stateID:"' + stateID + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var cityList = JSON.parse(response.d);
                $("#ddlSubCustomerCity").empty();
                if (cityList.length !== 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlSubCustomerCity").append(options1);
                    for (var c = 0; c < cityList.length; c++) {
                        var bill3 = "";
                        bill3 = '<option value=' + cityList[c].cityid + '>' + cityList[c].cityname + '</option>';
                        $("#ddlSubCustomerCity").append(bill3);
                    }
                }
                else {
                    $("#ddlSubCustomerCity").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlSubCustomerCity").append(options01);
                }
                if (cityid !== "" || cityid !== null) {
                    $("#ddlSubCustomerCity").val(cityid);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function submitCustomerData() {
    var customerName = $("#txtCustomerName").val();
    var customerAddress = $("#txtCustomerAddress").val();
    if (customerName === "" || customerName === null) {
        alert("Please Select Customer");
        return false;
    }
    if (customerAddress === "" || customerAddress === null) {
        alert("Please Enter Address");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitCustomer',
        data: '{customername:"' + customerName + '",Address:"' + customerAddress + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var results = JSON.parse(response.d);
                var customerList = results.customerL;
                var retMessage = results.retMessage;
                if (customerList.length !== 0) {
                    $("#ddCustomerAdd").empty();
                    $("#ddlDeliveryCustomer").empty();
                    $("#ddlPickupCustomer").empty();
                    var options4 = "<option value=''>--Select--</option>";
                    $("#ddCustomerAdd").append(options4);
                    $("#ddlDeliveryCustomer").append(options4);
                    $("#ddlPickupCustomer").append(options4);
                    for (var d = 0; d < customerList.length; d++) {
                        var bill4 = "";
                        bill4 = '<option value=' + customerList[d].customerid + '>' + customerList[d].customername + '</option>';
                        $("#ddCustomerAdd").append(bill4);
                        $("#ddlDeliveryCustomer").append(bill4);
                        $("#ddlPickupCustomer").append(bill4);
                    }
                }
                alert(retMessage);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function addSubCustomerData() {
    //var customerID = $('#ddCustomerAdd option:selected').val();
    //var customerName = $('#ddCustomerAdd option:selected').text();
    //var subCustomer = $("#txtSubCustomerName").val();
    //var address = $("#txtSubCustomerAdd").val();
    //var stateID = $('#ddlSubCustomerState option:selected').val();
    //var stateName = $('#ddlSubCustomerState option:selected').text();
    //var cityID = $('#ddlSubCustomerCity option:selected').val();
    //var cityName = $('#ddlSubCustomerCity option:selected').text();
    //var pincode = $("#txtSubCustomerPincode").val();
    //var person = $("#txtSubCustomerPerosn").val();
    //var phone = $("#txtSubCustomerPhone").val();
    //var cnt = 0;
    //if (customerID === "" || customerID === null) {
    //    alert("Please Select Customer");
    //    return false;
    //}
    //if (subCustomer === "" || subCustomer === null) {
    //    alert("Please Enter subCustomer");
    //    return false;
    //}
    //if (address === "" || address === null) {
    //    alert("Please Enter address");
    //    return false;
    //}
    //if (stateID === "" || stateID === null) {
    //    alert("Please Select State");
    //    return false;
    //}
    //if (cityID === "" || cityID === null) {
    //    alert("Please Select City");
    //    return false;
    //}
    //if (pincode === "" || pincode === null) {
    //    alert("Please Enter Pincode");
    //    return false;
    //}
    //$('#tbodySubcustomerData tr').each(function (i, el) {
    //    var subCustomervalue = $(el).children().eq(2).text().toLowerCase();
    //    if (subCustomervalue === subCustomer.toLowerCase()) {
    //        alert("Sub Customer already exists");
    //        cnt = cnt + 1;
    //        return false;
    //    }
    //});
    //if (cnt === 0) {
    //    var bind2 = "";
    //    bind2 += '<tr><td class="hdndisplay1">' + customerID + '</td><td>' + customerName + '</td><td class="hdndisplay1">&nbsp;</td><td>' + subCustomer + '</td><td>' + address + '</td><td class="hdndisplay1">' + stateID + '</td><td>' + stateName + '</td><td class="hdndisplay1">' + cityID + '</td><td>' + cityName + '</td><td>' + pincode + '</td><td>' + person + '</td><td>' + phone + '</td>';
    //    bind2 += '<td class="thOTP"><div class="StopHeaderOption"> <div class="btnDeleteData"><a href="#" class="icoClose" title="Edit" onclick="editSubcustomer(this)"><i class="fa fa-pencil"></i></a></div><div class="btnDeleteData"><a href="#" class="icoClose" onclick="deleteSubcustomer(this)" title="Delete/Replace"><i class="fa fa-close"></i></a></div></div></td></tr>';
    //    $("#tbodySubcustomerData").append(bind2);
    //}
}
$(".deleteSub").click(function (event) {
    $(this).closest('tr').remove();
});

function deleteSubcustomer(current) {
    if (confirm("Are you sure you want to delete this?")) {
        var stateid = $(current).closest("tr").find('td:eq(5)').text();
        var customerid = $(current).closest("tr").find('td:eq(0)').text();
        var subcustomerid = $(current).closest("tr").find('td:eq(2)').text();
        var subcustomername = $(current).closest("tr").find('td:eq(3)').text();
        var address = $(current).closest("tr").find('td:eq(4)').text();
        var cityid = $(current).closest("tr").find('td:eq(7)').text();
        var pincode = $(current).closest("tr").find('td:eq(9)').text();
        var contactperson = $(current).closest("tr").find('td:eq(10)').text();
        var contactno = $(current).closest("tr").find('td:eq(11)').text();
        var subCustomer = {};
        subCustomer.subcustomerid = subcustomerid;
        subCustomer.customerid = customerid;
        subCustomer.subcustomername = subcustomername;
        subCustomer.stateid = stateid;
        subCustomer.cityid = cityid;
        subCustomer.address = address;
        subCustomer.pincode = pincode;
        subCustomer.contactperson = contactperson;
        subCustomer.contactno = contactno;
        subCustomer.address = address;
        subCustomer.action = "DELETE";

        $.ajax({
            type: "POST",
            url: 'BGSjob.aspx/submitSubCustomer',
            data: '{job: ' + JSON.stringify(subCustomer) + '}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var result = JSON.parse(response.d);
                    var retMessage = result.retMessage;
                    $("#hdnSubcustomerid").val('');
                    BindSubCustomerData();
                    resetSubCustomerData();
                    alert(retMessage);
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
        $(current).closest('tr').remove();
    }
    else {

        return false;
    }
}


function editSubcustomer(current) {
    //var checkID = current.id;
    if (confirm("Are you sure you want to Edit this?")) {
        var cityid = $(current).closest("tr").find('td:eq(7)').text();
        var stateid = $(current).closest("tr").find('td:eq(5)').text();
        $("#ddlSubCustomerState").val(stateid);
        BindSubCustomerCity(stateid, cityid);
        var customerid = $(current).closest("tr").find('td:eq(0)').text();
        var Subcustomerid = $(current).closest("tr").find('td:eq(2)').text();
        var subcustomername = $(current).closest("tr").find('td:eq(3)').text();
        var address = $(current).closest("tr").find('td:eq(4)').text();
        var pincode = $(current).closest("tr").find('td:eq(9)').text();
        var contactperson = $(current).closest("tr").find('td:eq(10)').text();
        var contactno = $(current).closest("tr").find('td:eq(11)').text();
        $("#hdnSubcustomerid").val(Subcustomerid);
        $("#ddCustomerAdd").val(customerid);
        $("#txtSubCustomerName").val(subcustomername);
        $("#txtSubCustomerAdd").val(address);
        //$("#ddlSubCustomerCity").val(cityid);
        $("#txtSubCustomerPincode").val(pincode);
        $("#txtSubCustomerPerosn").val(contactperson);
        $("#txtSubCustomerPhone").val(contactno);
        $("a.submitSubCustomer").removeClass("disabledbtn");
        $("a.addSubCustomerDataReset").removeClass("disabledbtn");
    }
    else {

        return false;
    }
}

function submitSubCustomer(action) {
    var subcustomerid = $("#hdnSubcustomerid").val();
    var customerid = $('#ddCustomerAdd option:selected').val();
    var subcustomername = $('#txtSubCustomerName').val();
    var stateID = $("#ddlSubCustomerState option:selected").val();
    var cityID = $("#ddlSubCustomerCity option:selected").val();
    var pincode = $("#txtSubCustomerPincode").val();
    var contactperson = $('#txtSubCustomerPerosn').val();
    var contactno = $("#txtSubCustomerPhone").val();
    var address = $("#txtSubCustomerAdd").val();

    if (customerid === "" || customerid === null) {
        alert("Please Select Customer");
        return false;
    }
    if (subcustomername === "" || subcustomername === null) {
        alert("Please Enter subCustomer");
        return false;
    }
    if (address === "" || address === null) {
        alert("Please Enter address");
        return false;
    }
    if (stateID === "" || stateID === null) {
        alert("Please Select State");
        return false;
    }
    if (cityID === "" || cityID === null) {
        alert("Please Select City");
        return false;
    }
    if (pincode === "" || pincode === null) {
        alert("Please Enter Pincode");
        return false;
    }
    var subCustomer = {};
    subCustomer.subcustomerid = subcustomerid;
    subCustomer.customerid = customerid;
    subCustomer.subcustomername = subcustomername;
    subCustomer.stateid = stateID;
    subCustomer.cityid = cityID;
    subCustomer.address = address;
    subCustomer.pincode = pincode;
    subCustomer.contactperson = contactperson;
    subCustomer.contactno = contactno;
    subCustomer.address = address;
    subCustomer.action = action;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitSubCustomer',
        data: '{job: ' + JSON.stringify(subCustomer) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var result = JSON.parse(response.d);
                var retMessage = result.retMessage;
                $("#hdnSubcustomerid").val('');
                BindSubCustomerData();
                resetSubCustomerData();
                alert(retMessage);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
    return false;
}

$("#ddlPickupLocation").change(function () {
    BindAddressPickup();
});

function BindAddressPickup() {
    var locationID = $('#ddlPickupLocation option:selected').val();
    if (locationID === "" || locationID === null) {
        return false;
    }
    $("#txtPickupAddress").val('');
    $("#txtPickupPincode").val('');
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetBGSAddressPickup',
        data: '{locationID:"' + locationID + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var res = JSON.parse(response.d);
                $("#txtPickupAddress").val(res.address);
                $("#txtPickupPincode").val(res.pincode);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlDeliveryLocation").change(function () {
    BindAddressDelivery();
});

function BindAddressDelivery() {
    var locationID = $('#ddlDeliveryLocation option:selected').val();
    if (locationID === "" || locationID === null) {
        return false;
    }
    $("#txtDeliveryAddress").val('');
    $("#txtDeliveryPincode").val('');
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetBGSAddressPickup',
        data: '{locationID:"' + locationID + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var res = JSON.parse(response.d);
                $("#txtDeliveryAddress").val(res.address);
                $("#txtDeliveryPincode").val(res.pincode);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


$("#ddlDeliveryBranch").change(function () {
    bindDeliveryRoute();
});

$("#txtDeliveryDate").change(function () {
    bindDeliveryRoute();
});
function bindDeliveryRoute() {
    var branchid = $('#ddlDeliveryBranch option:selected').val();
    var deliverytype = $("input[type='radio'][name='chkDeliveryType']:checked").val();
    var DeliveryDate = $('#txtDeliveryDate').val();
    if (branchid === "" || branchid === null || DeliveryDate === undefined) {
        alert("Please Select Delivery Branch");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsRouteDeliveryData',
        data: '{DeliveryDate:"' + DeliveryDate + '",branchid:"' + branchid + '",deliverytype:"' + deliverytype + '"}',

        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
               
                var routeList = JSON.parse(response.d);
                $("#ddlDeliveryRoute").empty();
                if (routeList.length !== 0) {
                   
                    var options5 = "<option value=''>--Select--</option>";
                    $("#ddlDeliveryRoute").append(options5);
                    for (var e = 0; e < routeList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + routeList[e].dailyrunid + '>' + routeList[e].routeno + '</option>';
                        $("#ddlDeliveryRoute").append(bill5);
                    }
                }
                else {
                    $("#ddlDeliveryRoute").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlDeliveryRoute").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function ViewChallanData(dailyruniacid, jobid) {
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/BGS_GetImagePath',
        data: '{dailyruniacid:"' + dailyruniacid + '",jobid:"' + jobid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var imageFile = JSON.parse(response.d);
                $("#challanModal").addClass("md-show");
                if (imageFile.length !== 0) {
                    $("#tbodyChallamImage").empty();
                    for (var s = 0; s < imageFile.length; s++) {
                        var srNo = s + 1;
                        var bind2 = "";
                        bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplay1">' + imageFile[s].photoid + '</td><td class="hdndisplay1">' + imageFile[s].dailyruniacid + '</td><td>' + imageFile[s].jobid + '</td><td>' + imageFile[s].capturedon + '</td>';
                        bind2 += '<td>' + imageFile[s].phototype + '</td> <td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openChallanSlip(this)"/></td> </tr> ';
                        $("#tbodyChallamImage").append(bind2);
                    }
                }
                else {
                    $("#tbodyChallamImage").empty();
                    var emptyRoute1 = '<tr><td colspan="6" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="images/no-found.png" /></td></tr>';
                    $("#tbodyChallamImage").append(emptyRoute1);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function openChallanSlip(current) {
    var image = $(current).attr('src');
    $("#challanImage").empty();
    var images = "<img id='imgrotates' class='imgrotate1 imgthumbnail' src='" + image + "' />";
    $("#challanImage").append(images);
    $("#challanModal").removeClass("md-show");
    $("#modelImages").addClass("md-show");
}


$("input[name='chkDeliveryType']").click(function () {
    if ($("#chkDoor").is(":checked")) {
        $("#ddlDeliveryRoute").show();
        $("#lblDeliveryRoute").show();
        bindDeliveryRoute();
    }
    else {
        $("#ddlDeliveryRoute").hide();
        $("#lblDeliveryRoute").hide();
       // bindDeliveryRoute();
    }
});

function roundVal(num, n) {
    return parseFloat(Math.round(num * Math.pow(10, n)) / Math.pow(10, n)).toFixed(n);
}

function isValidText(evt) {
    var txt = String.fromCharCode(evt.which);
    if (!txt.match("[a-zA-Z ]")) {
        return false;
    }
}

function isValidAlphaNum(evt) {
    var txt = String.fromCharCode(evt.which);
    if (!txt.match(/^[a-zA-Z0-9 ]/)) {
        return false;
    }
}


$("#ddlTransferUnit").change(function () {
    var deliveryUnit = $(this).val();
    $("#ddlTransferNetUnit").val(deliveryUnit);
});


$("#ddlTransferCommodity").change(function () {
    BindTransferSubcommodity();
});

function BindTransferSubcommodity() {
    var parentcommodityid = $('#ddlTransferCommodity option:selected').val();
    if (parentcommodityid === "" || parentcommodityid === null) {
        alert("Please Select Transfer Commodity");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsSubCommodity',
        data: '{parentcommodityid:"' + parentcommodityid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var subCommodityList = JSON.parse(response.d);
                $("#ddlTransferSubCommodity").empty();
                if (subCommodityList.length !== 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlTransferSubCommodity").append(options1);
                    for (var e = 0; e < subCommodityList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + subCommodityList[e].commodityid + '>' + subCommodityList[e].commodityname + '</option>';
                        $("#ddlTransferSubCommodity").append(bill5);
                    }
                }
                else {
                    $("#ddlTransferSubCommodity").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlTransferSubCommodity").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

$("#ddlTransferFromBranch").change(function () {
    bindTransferRouteData();
});

$("#txtTransferDate").change(function () {
    bindTransferRouteData();
});

function bindTransferRouteData() {
    var pickupDate = $("#txtTransferDate").val();
    var branchid = $('#ddlTransferFromBranch option:selected').val();
    if (branchid === "" || branchid === null) {
        alert("Please Select Transfer Branch");
        return false;
    }
    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/GetbgsRouteData',
        data: '{pickupDate:"' + pickupDate + '",branchid:"' + branchid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var routeList = JSON.parse(response.d);
                $("#ddlTransferRoute").empty();
                if (routeList.length !== 0) {
                    var options5 = "<option value=''>--Select--</option>";
                    $("#ddlTransferRoute").append(options5);
                    for (var e = 0; e < routeList.length; e++) {
                        var bill5 = "";
                        bill5 = '<option value=' + routeList[e].dailyrunid + '>' + routeList[e].routeno + '</option>';
                        $("#ddlTransferRoute").append(bill5);
                    }
                }
                else {
                    $("#ddlTransferRoute").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlTransferRoute").append(options01);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function submitTransferJOBData() {
    var jobid = $("#txtBGSJOBID").val();
    var frombranchID = $('#ddlTransferFromBranch option:selected').val();
    var tobranchid = $('#ddlTransferToBranch option:selected').val();
    var customerID = $('#ddlTransferCustomer option:selected').val();
    var customerName = $('#ddlTransferCustomer option:selected').text();
    var billtocustomerid = $('#ddlTransferBilling option:selected').val();
    var billtocustomername = $('#ddlTransferBilling option:selected').text();
    var TransferCommodity = $('#ddlTransferCommodity option:selected').val();
    var TransferSubCommodity = $('#ddlTransferSubCommodity option:selected').val();
    var QTY = $('#txtTransferQTY').val();
    var QtyTypeID = $('#ddlTransferQtyType option:selected').val();
    var grossweight = $('#txtTransferGrossWeight').val();
    var deliveryUnitID = $('#ddlTransferUnit option:selected').val();
    var deliveryUnitType = $('#ddlTransferUnit option:selected').text();
    var NetWeight = $('#txtTransferNetWeight').val();
    var NetWeightUnitID = $('#ddlTransferNetUnit option:selected').val();
    var NetWeightUnitType = $('#ddlTransferNetUnit option:selected').text();
    var TransferDate = $("#txtTransferDate").val();
    var dailyrunid = $('#ddlTransferRoute option:selected').val();
    var customer_ref_no = $("#txtTransferCustomerRef").val();
    var TransferMOBNo = $("#txtTransferMOBNo").val();
    //var deliverytype = $("input[type='radio'][name='chkDeliveryType']:checked").val();

    if (frombranchID === "" || frombranchID === null || frombranchID === undefined) {
        alert("Please select Transfer From branch");
        return false;
    }
    if (tobranchid === "" || tobranchid === null || tobranchid === undefined) {
        alert("Please select Transfer To branch");
        return false;
    }
    if (frombranchID === tobranchid) {
        alert("From and To Branch can't be same");
        return false;
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (billtocustomerid === "" || billtocustomerid === "0" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select billing Customer");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select Transfer Customer");
        return false;
    }
    if (TransferCommodity === "" || TransferCommodity === null || TransferCommodity === undefined) {
        alert("Please select Transfer Commodity");
        return false;
    }
    if (TransferSubCommodity === "" || TransferSubCommodity === null || TransferSubCommodity === undefined) {
        alert("Please select Transfer SubCommodity");
        return false;
    }
    if (QTY === "" || QTY === null || QTY === undefined) {
        alert("Please enter Transfer QTY.");
        return false;
    }
    if (QtyTypeID === "" || QtyTypeID === null || QtyTypeID === undefined) {
        alert("Please select Transfer QTY Type");
        return false;
    }
    if (grossweight === "" || grossweight === null || grossweight === undefined) {
        alert("Please Enter Transfer Gross Weight");
        return false;
    }
    if (deliveryUnitID === "" || deliveryUnitID === null || deliveryUnitID === undefined) {
        alert("Please select Transfer Unit");
        return false;
    }
    if (NetWeight === "" || NetWeight === null || NetWeight === undefined) {
        alert("Please Enter Transfer net Weight");
        return false;
    }
    if (NetWeightUnitID === "" || NetWeightUnitID === null || NetWeightUnitID === undefined) {
        alert("Please Select Transfer NetWeight Unit");
        return false;
    }
    if (TransferDate === "" || TransferDate === null || TransferDate === undefined) {
        alert("Please Enter Transfer Date");
        return false;
    }
    var bgsTransferData = {};
    bgsTransferData.jobid = jobid;
    bgsTransferData.branchid = frombranchID;
    bgsTransferData.tobranchid = tobranchid;
    bgsTransferData.customerid = customerID;
    bgsTransferData.customername = customerName;
    bgsTransferData.billtocustomerid = billtocustomerid;
    bgsTransferData.billtocustomername = billtocustomername;
    bgsTransferData.commodityid = TransferCommodity;
    bgsTransferData.subcommodityid = TransferSubCommodity;
    bgsTransferData.jobtype = "TRANSFER";
    bgsTransferData.jobdate = TransferDate;
    bgsTransferData.qty = QTY;
    bgsTransferData.QtyTypeID = QtyTypeID;
    bgsTransferData.grossweight = grossweight;
    bgsTransferData.grossweight_unitid = deliveryUnitID;
    bgsTransferData.grossweight_unitType = deliveryUnitType;
    bgsTransferData.netweight = NetWeight;
    bgsTransferData.netweight_unitid = NetWeightUnitID;
    bgsTransferData.netweight_unitType = NetWeightUnitType;
    bgsTransferData.customer_ref_no = customer_ref_no;
    bgsTransferData.dailyrunid = dailyrunid;
    bgsTransferData.mawbno = TransferMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBData',
        data: '{job: ' + JSON.stringify(bgsTransferData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblTransferResult").empty();
                var result = job.returnMessage;
                var finalString = "";
                if (result.length > 45) {
                    finalString = result.substring(0, 42) + "....";
                }
                else {
                    finalString = result;
                }
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblTransferResult").append(htmlData);
                if (job.retval === "Success") {
                    $('#btnTransferSaveData').removeClass("disabledbtn");
                    $('#btnTransferSaveData').addClass("disabledbtn");
                    $('#btnAddNewTransfer').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


function submitTransferJOBDataUpdate() {
    var jobid = $("#txtBGSJOBID").val();
    var frombranchID = $('#ddlTransferFromBranch option:selected').val();
    var tobranchid = $('#ddlTransferToBranch option:selected').val();
    var customerID = $('#ddlTransferCustomer option:selected').val();
    var customerName = $('#ddlTransferCustomer option:selected').text();
    var billtocustomerid = $('#ddlTransferBilling option:selected').val();
    var billtocustomername = $('#ddlTransferBilling option:selected').text();
    var TransferCommodity = $('#ddlTransferCommodity option:selected').val();
    var TransferSubCommodity = $('#ddlTransferSubCommodity option:selected').val();
    var QTY = $('#txtTransferQTY').val();
    var QtyTypeID = $('#ddlTransferQtyType option:selected').val();
    var grossweight = $('#txtTransferGrossWeight').val();
    var deliveryUnitID = $('#ddlTransferUnit option:selected').val();
    var deliveryUnitType = $('#ddlTransferUnit option:selected').text();
    var NetWeight = $('#txtTransferNetWeight').val();
    var NetWeightUnitID = $('#ddlTransferNetUnit option:selected').val();
    var NetWeightUnitType = $('#ddlTransferNetUnit option:selected').text();
    var TransferDate = $("#txtTransferDate").val();
    var dailyrunid = $('#ddlTransferRoute option:selected').val();
    var customer_ref_no = $("#txtTransferCustomerRef").val();
    var TransferMOBNo = $("#txtTransferMOBNo").val();
    //var deliverytype = $("input[type='radio'][name='chkDeliveryType']:checked").val();

    if (frombranchID === "" || frombranchID === null || frombranchID === undefined) {
        alert("Please select Transfer From branch");
        return false;
    }
    if (tobranchid === "" || tobranchid === null || tobranchid === undefined) {
        alert("Please select Transfer To branch");
        return false;
    }
    if (frombranchID === tobranchid) {
        alert("From and To Branch can't be same");
        return false;
    }
    if (dailyrunid === null || dailyrunid === "") {
        dailyrunid = "0";
    }
    if (billtocustomerid === "" || billtocustomerid === "0" || billtocustomerid === null || billtocustomerid === undefined) {
        alert("Please select billing Customer");
        return false;
    }
    if (customerID === "" || customerID === null || customerID === undefined) {
        alert("Please select Transfer Customer");
        return false;
    }
    if (TransferCommodity === "" || TransferCommodity === null || TransferCommodity === undefined) {
        alert("Please select Transfer Commodity");
        return false;
    }
    if (TransferSubCommodity === "" || TransferSubCommodity === null || TransferSubCommodity === undefined) {
        alert("Please select Transfer SubCommodity");
        return false;
    }
    if (QTY === "" || QTY === null || QTY === undefined) {
        alert("Please enter Transfer QTY.");
        return false;
    }
    if (QtyTypeID === "" || QtyTypeID === null || QtyTypeID === undefined) {
        alert("Please select Transfer QTY Type");
        return false;
    }
    if (grossweight === "" || grossweight === null || grossweight === undefined) {
        alert("Please Enter Transfer Gross Weight");
        return false;
    }
    if (deliveryUnitID === "" || deliveryUnitID === null || deliveryUnitID === undefined) {
        alert("Please select Transfer Unit");
        return false;
    }
    if (NetWeight === "" || NetWeight === null || NetWeight === undefined) {
        alert("Please Enter Transfer net Weight");
        return false;
    }
    if (NetWeightUnitID === "" || NetWeightUnitID === null || NetWeightUnitID === undefined) {
        alert("Please Select Transfer NetWeight Unit");
        return false;
    }
    if (TransferDate === "" || TransferDate === null || TransferDate === undefined) {
        alert("Please Enter Transfer Date");
        return false;
    }
    var bgsTransferData = {};
    bgsTransferData.jobid = jobid;
    bgsTransferData.branchid = frombranchID;
    bgsTransferData.tobranchid = tobranchid;
    bgsTransferData.customerid = customerID;
    bgsTransferData.customername = customerName;
    bgsTransferData.billtocustomerid = billtocustomerid;
    bgsTransferData.billtocustomername = billtocustomername;
    bgsTransferData.commodityid = TransferCommodity;
    bgsTransferData.subcommodityid = TransferSubCommodity;
    bgsTransferData.jobtype = "TRANSFER";
    bgsTransferData.jobdate = TransferDate;
    bgsTransferData.qty = QTY;
    bgsTransferData.QtyTypeID = QtyTypeID;
    bgsTransferData.grossweight = grossweight;
    bgsTransferData.grossweight_unitid = deliveryUnitID;
    bgsTransferData.grossweight_unitType = deliveryUnitType;
    bgsTransferData.netweight = NetWeight;
    bgsTransferData.netweight_unitid = NetWeightUnitID;
    bgsTransferData.netweight_unitType = NetWeightUnitType;
    bgsTransferData.customer_ref_no = customer_ref_no;
    bgsTransferData.dailyrunid = dailyrunid;
    bgsTransferData.mawbno = TransferMOBNo;

    $.ajax({
        type: "POST",
        url: 'BGSjob.aspx/submitBGSJOBDataUpdate',
        data: '{job: ' + JSON.stringify(bgsTransferData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var job = JSON.parse(response.d);
                $("#lblTransferResult").empty();
                var result = job.returnMessage;
                var finalString = "";
                if (result.length > 45 && result !== null) {
                    finalString = result.substring(0, 42) + "....";
                }
                else {
                    finalString = result;
                }
                var htmlData = '<a title="' + result + '">' + finalString + '</a>';
                $("#lblTransferResult").append(htmlData);
                if (job.retval === "Success") {
                    $('#btnTransferSaveData').removeClass("disabledbtn");
                    $('#btnTransferSaveData').addClass("disabledbtn");
                    $('#btnAddNewTransfer').removeClass("disabledbtn");
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


//JOB Created Successfully.Job# is: 14130
//-Not assigned in Route : 
//If return Status is success then AddNew OPtion should be visible in all 3 TABs