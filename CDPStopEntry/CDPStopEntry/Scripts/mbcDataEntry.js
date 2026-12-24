var cdpSiteURL, delay;
var activeAjaxConnections = 0;
var isFirstTimeLoad = true;
$(function () {
    setTimeout(CheckAjax, 100);
    setTimeout(DoNotCall, 100);
    delay = 500;
});
function DoNotCall() {
    isFirstTimeLoad: false;
}
function CheckAjax() {
    if (activeAjaxConnections === 0) {
        $(".loaderGIF").delay(2000).hide();
    }
    else {
        $(".loaderGIF").delay(2000).show();
    }
    setTimeout(CheckAjax, 150);
}

var errorAjax = "Plese Contact Admin";
$(document).ready(function () {
    cdpSiteURL = $("#hdnCDPSiteURL").val();

});

function getMBCServiceCustomer() {
    var billtocustomerid = $('#ddlMBCBillingCustomer option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/MBC/getMBCServiceCustomer',
        data: '{billtocustomerid:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var customerList = results;
            $("#ddlMBCCustomer").empty();
            if (customerList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlMBCCustomer").append(options1);
                for (var a = 0; a < customerList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                    $("#ddlMBCCustomer").append(bill1);
                }
            }
            else {
                $("#ddlMBCCustomer").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlMBCCustomer").append(options01);
            }
            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


function getMBCEmployee() {
    var branchid = $('#ddlMBCBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/MBC/GetMBCBillingEmpoyee',
        data: '{branchid:"' + branchid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var EmpList = results;
            $("#ddlMBCEmployee").empty();
            if (EmpList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlMBCEmployee").append(options1);
                for (var a = 0; a < EmpList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + EmpList[a].employeeid + '>' + EmpList[a].employeename + '</option>';
                    $("#ddlMBCEmployee").append(bill1);
                }
            }
            else {
                $("#ddlMBCEmployee").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlMBCEmployee").append(options01);
            }
            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function submitMBCDataEntry_Data() {
    var dailyrunmbcheaderid = $("#hdnDailyrunmbcheaderid").val();
    var dailyrunmbcid = $("#hdnDailyrunmbcid").val();
    var arrivaldate = $("#txtArrivalDate").val();
    var arrivaltime = $("#txtArrivalTime").val();
    var departuredate = $("#txtDepartureDate").val();
    var departuretime = $("#txtDepartureTime").val();

    if (arrivaldate === "" || arrivaldate === null) {
        swal("Empty Field", "Please Select Arrivaldate", "error");
        return false;
    }
    if (arrivaltime === "" || arrivaltime === null) {
        swal("Empty Field", "Please Select Arrivaltime", "error");
        return false;
    }
    if (departuretime === "" || departuretime === null) {
        swal("Empty Field", "Please Select Departuretime", "error");
        return false;
    }
    if (departuretime === "" || departuretime === null) {
        swal("Empty Field", "Please Select Departuretime", "error");
        return false;
    }

    calculateDutyHourSetting();

    var physical = $("#txtBundlePhysical").val();
    var machine = $("#txtBundleMachine").val();
    var remarks = $("#txtDataEntryRemark").val().trim();
    var dutySetting = $("#hdnDutyHourSetting").val();
    var totalDutyHours = $("#hdnCalculateHours").val();
    var isMBCBudelCountRequired = $("#hdnisMBCBudelCountRequired").val();

    var startTime = parseInt(dutySetting.replace('.', ''));
    var endTime = parseInt(totalDutyHours.replace('.', ''));
    if (endTime < startTime && remarks === "") {
        swal("Error", "Duty Hours is less Please Enter Remark", "info");
        return false;
    }
    if (endTime < startTime && remarks.length < 5) {
        swal("Empty Field", "Please Enter Remark Min 5 Char", "info");
        return false;
    }

    //if (isMBCBudelCountRequired === "YES" && physical === "" && machine === "")
    if (isMBCBudelCountRequired === "YES" && physical === "0" && machine === "0")
    {
        swal("Empty Field", "Please Enter Bundle Count", "error");
        return false;
    }
    if(isMBCBudelCountRequired === "YES" && physical === "" && machine === "")
    {
        swal("Empty Field", "Please Enter Bundle Count", "error");
        return false;
    }

    var dataEntry = {};
    dataEntry.dailyrunmbcheaderid = dailyrunmbcheaderid;
    dataEntry.dailyrunmbcid = dailyrunmbcid;
    dataEntry.arrivaldate = arrivaldate;
    dataEntry.arrivaltime = arrivaltime;
    dataEntry.departuredate = departuredate;
    dataEntry.departuretime = departuretime;
    dataEntry.bundelcount_physical = physical;
    dataEntry.bundelcount_machine = machine;
    dataEntry.remarks = remarks;    

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/submitMBCDataEntry_Data',
        data: '{dataEntry: ' + JSON.stringify(dataEntry) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retStatus === "Failed") {
                swal("Error", retMessage, "error");
            }
            if (results.retStatus === "SUCCESS") {
                swal("Success", retMessage, "success");
                SearchMBC_DataEntry();
            }

            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function SearchMBC_DataEntry() {
    clearValue();
    var branchid = $('#ddlMBCBranch option:selected').val();
    var billtocustomerid = $("#ddlMBCBillingCustomer option:selected").val();
    var servicecustomerid = $("#ddlMBCCustomer option:selected").val();
    var rundate = $("#txtMBCRunDate").val();
    var stopName = $("#txtStopName").val();
    var mbcEmployee = $("#ddlMBCEmployee option:selected").val();

    var selectDate = $('#txtMBCRunDate').val().split("-").reverse().join("/");
    var CurrentDate = new Date();
    var SelectedDate = new Date(selectDate);
    if (CurrentDate < SelectedDate) {
        swal("Error", "RunDate is more than CurrentDate", "error");
        return false;
    }

    if (branchid === "" || branchid === null) {
        swal("Empty Field", "Please Select Branch", "error");
        return false;
    }
    if (rundate === "" || rundate === null) {
        swal("Empty Field", "Please Select Run date", "error");
        return false;
    }
    $("#txtArrivalDate").val(rundate);
    $("#txtDepartureDate").val(rundate);
    var dataEntry = {};
    dataEntry.branchid = branchid;
    dataEntry.billtocustomerid = billtocustomerid;
    dataEntry.servicecustomerid = servicecustomerid;
    dataEntry.rundate = rundate;
    dataEntry.stopName = stopName;
    dataEntry.mbcEmployee = mbcEmployee;
    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/MBC/SearchMBCDataEntry',
        data: '{cdp: ' + JSON.stringify(dataEntry) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var result = JSON.parse(response);
            var dEntryList = result.dEntryList;
            var fEntryList = result.finalEntryList;
            if (dEntryList.length !== 0) {
                $("#tbodyMBCDataEntry").empty();
                for (var r = 0; r < dEntryList.length; r++) {
                    var bind12 = "";
                    bind12 += '<tr><td style="display:flex"><a href="#" class="btnsm" title="Add" onclick="addMBCDataEntry(this)"><i class="fa fa-edit"></i></a><a href="#" class="btnsm" title="Cancel" onclick="cancelMBCDataEntry(this)"><i class="fa fa-close"></i></a></td><td class="hdndisplayData">' + dEntryList[r].dailyrunmbcheaderid + '</td><td class="hdndisplayData">' + dEntryList[r].dailyrunmbcid + '</td><td class="hdndisplayData">' + dEntryList[r].branchid + '</td><td class="hdndisplayData">' + dEntryList[r].branchname + '</td><td class="hdndisplayData">' + dEntryList[r].billtocustomerid + '</td><td class="hdndisplayData">' + dEntryList[r].customerid + '</td><td class="hdndisplayData">' + dEntryList[r].stopid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + dEntryList[r].arrivaldate + '</td><td class="hdndisplayData">' + dEntryList[r].arrivaltime + '</td><td class="hdndisplayData">' + dEntryList[r].departuredate + '</td><td class="hdndisplayData">' + dEntryList[r].departuretime + '</td><td class="hdndisplayData">' + dEntryList[r].employeeid + '</td><td class="hdndisplayData">' + dEntryList[r].roleid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + dEntryList[r].statusid + '</td><td class="hdndisplayData">' + dEntryList[r].dataentrystatus + '</td><td class="hdndisplayData">' + dEntryList[r].bundelcount_physical + '</td><td class="hdndisplayData">' + dEntryList[r].bundelcount_machine + '</td><td>' + dEntryList[r].stopname + '</td><td>' + dEntryList[r].stopdesc + '</td><td>' + dEntryList[r].role + '</td><td>' + dEntryList[r].billtocustomer + '</td><td>' + dEntryList[r].customername + '</td><td>' + dEntryList[r].employeename + '</td><td class="hdndisplayData">' + dEntryList[r].DutyHourSetting + '</td>';
                    bind12 += '<td class="hdndisplayData">' + dEntryList[r].isMBCBudelCountRequired + '</td></tr>';
                    
                    $("#tbodyMBCDataEntry").append(bind12);
                }
            }
            else {
                $("#tbodyMBCDataEntry").empty();
                var emptyRoute1 = '<tr> <td colspan="6" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyMBCDataEntry").append(emptyRoute1);
            }
            if (fEntryList.length !== 0) {
                $("#tbodyDataEntryFinalList").empty();
                for (var i = 0; i < fEntryList.length; i++) {
                    var bind02 = "";
                    var dataentrystatus = fEntryList[i].dataentrystatus;
                    var dataentryfrom = fEntryList[i].dataentryfrom;
                    //if (dataentrystatus === "Cancelled") {
                    //    bind02 += '<tr><td width="20px"></td><td class="hdndisplayData">' + fEntryList[i].dailyrunmbcheaderid + '</td><td class="hdndisplayData">' + fEntryList[i].dailyrunmbcid + '</td><td class="hdndisplayData">' + fEntryList[i].branchid + '</td><td class="hdndisplayData">' + fEntryList[i].branchname + '</td><td class="hdndisplayData">' + fEntryList[i].billtocustomerid + '</td><td class="hdndisplayData">' + fEntryList[i].customerid + '</td><td class="hdndisplayData">' + fEntryList[i].stopid + '</td>'; }
                    //else {
                    bind02 += '<tr><td style="display:flex"><a title="Click" class="btnsm" href="#" onclick="editMBCDataEntry(this)"><i class="fa fa-edit"></i></a>';
                    if (dataentryfrom === "PDA") {
                        bind02 += '<a href="#" class="btnsm" title="Cancel" onclick="imageMBCDataEntry(this)"><i class="fa fa-image"></i></a>';
                    }
                    bind02 += '</td><td class="hdndisplayData" > ' + fEntryList[i].dailyrunmbcheaderid + '</td > <td class="hdndisplayData">' + fEntryList[i].dailyrunmbcid + '</td> <td class="hdndisplayData">' + fEntryList[i].branchid + '</td> <td class="hdndisplayData">' + fEntryList[i].branchname + '</td> <td class="hdndisplayData">' + fEntryList[i].billtocustomerid + '</td> <td class="hdndisplayData">' + fEntryList[i].customerid + '</td> <td class="hdndisplayData">' + fEntryList[i].stopid + '</td>'; 
                    bind02 += '<td class="hdndisplayData">' + fEntryList[i].arrivaldate + '</td><td class="hdndisplayData">' + fEntryList[i].arrivaltime + '</td><td class="hdndisplayData">' + fEntryList[i].departuredate + '</td><td class="hdndisplayData">' + fEntryList[i].departuretime + '</td><td class="hdndisplayData">' + fEntryList[i].employeeid + '</td><td class="hdndisplayData">' + fEntryList[i].roleid + '</td>';
                    bind02 += '<td class="hdndisplayData">' + fEntryList[i].statusid + '</td><td>' + fEntryList[i].dataentrystatus + '</td><td>' + fEntryList[i].stopname + '</td><td>' + fEntryList[i].stopdesc + '</td><td>' + fEntryList[i].role + '</td><td>' + fEntryList[i].billtocustomer + '</td><td>' + fEntryList[i].customername + '</td><td>' + fEntryList[i].arrivaldatetime + '</td>';
                    bind02 += '<td>' + fEntryList[i].departuredatetime + '</td><td>' + fEntryList[i].employeename + '</td><td>' + fEntryList[i].bundelcount_physical + '</td><td>' + fEntryList[i].bundelcount_machine + '</td><td class="hdndisplayData">' + fEntryList[i].DutyHourSetting + '</td><td class="hdndisplayData">' + fEntryList[i].isMBCBudelCountRequired + '</td><td class="hdndisplayData">' + fEntryList[i].reasonid + '</td><td class="hdndisplayData">' + fEntryList[i].remarks + '</td><td>' + fEntryList[i].dataentryfrom + '</td></tr>';
                   
                    $("#tbodyDataEntryFinalList").append(bind02);
                }
            }
            else {
                $("#tbodyDataEntryFinalList").empty();
                var emptyRoute2 = '<tr> <td colspan="11" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyDataEntryFinalList").append(emptyRoute2);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                //InvalidSession();
                location.reload();
            }
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else if (xhr.status === 401) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else if (xhr.status === 408) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

function addMBCDataEntry(current)
{
    $("#tblArrivalCancel").removeClass("hdndisplayData");
    var rundate = $("#txtMBCRunDate").val();
    $("#tblArrival1").removeClass("hdndisplayData");
    $("#tblArrival2").removeClass("hdndisplayData");
    $("#tblArrivalCancel").addClass("hdndisplayData");
    $("#hdntxtSubmitFlag").val("Add");
    $("#tbodyMBCDataEntry tr").removeClass("activeTr");
    $("#tbodyDataEntryFinalList tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcheaderid = $(current).closest("tr").find('td:eq(1)').text();
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(2)').text();
    var stopName = $(current).closest("tr").find('td:eq(18)').text();
    var stopDesc = $(current).closest("tr").find('td:eq(19)').text();
    var billing = $(current).closest("tr").find('td:eq(21)').text();
    var empName = $(current).closest("tr").find('td:eq(23)').text();
    var arrivaldate = $(current).closest("tr").find('td:eq(8)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(9)').text();
    var departuredate = $(current).closest("tr").find('td:eq(10)').text();
    var departuretime = $(current).closest("tr").find('td:eq(11)').text();
    var physical = $(current).closest("tr").find('td:eq(16)').text();
    var Machine = $(current).closest("tr").find('td:eq(17)').text();
    var DutyHourSetting = $(current).closest("tr").find('td:eq(24)').text();
    var isMBCBudelCountRequired = $(current).closest("tr").find('td:eq(25)').text();

    $("#lblStopName").text(stopName);
    $("#lblStopDesc").text(stopDesc);
    $("#lblBillingCus").text(billing);
    $("#lblEmpName").text(empName);
    $("#txtArrivalDate").val(rundate);
    $("#txtArrivalTime").val(arrivalTime);
    $("#txtDepartureDate").val(rundate);
    $("#txtDepartureTime").val(departuretime);
    $("#txtBundlePhysical").val(physical);
    $("#txtBundleMachine").val(Machine);
    $("#hdnDailyrunmbcheaderid").val(Dailyrunmbcheaderid);
    $("#hdnDailyrunmbcid").val(Dailyrunmbcid);
    $("#hdnDutyHourSetting").val(DutyHourSetting);
    $("#hdnisMBCBudelCountRequired").val(isMBCBudelCountRequired);
}

function imageMBCDataEntry(current)
{
    $("#tbodyMBCDataEntry tr").removeClass("activeTr");
    $("#tbodyDataEntryFinalList tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcheaderid = $(current).closest("tr").find('td:eq(1)').text();
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(2)').text();
    var stopName = $(current).closest("tr").find('td:eq(16)').text();

      $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/getImagePathDetails',
          data: '{Dailyrunmbcid:"' + Dailyrunmbcid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#tbodyMBCImage").empty();
            if (imageFile.length !== 0) {
                $("#MBCEntryImage").removeClass("md-show");
                $("#MBCEntryImage").addClass("md-show");
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunmbcid + '</td><td>' + imageFile[s].capturedon + '</td>';
                    bind2 += '<td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> <td>' + imageFile[s].phototype + '</td></tr> ';
                    $("#tbodyMBCImage").append(bind2);
                }
            }
            else {
                $("#tbodyMBCImage").empty();
                var emptyRoute1 = '<tr><td colspan="4" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyMBCImage").append(emptyRoute1);
            }

            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });



}

function editMBCDataEntry(current) {    

    $("#txtDateTimeFor").text("");
    $("#tbodyMBCDataEntry tr").removeClass("activeTr");
    $("#tbodyDataEntryFinalList tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcheaderid = $(current).closest("tr").find('td:eq(1)').text();
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(2)').text();
    var stopName = $(current).closest("tr").find('td:eq(16)').text();
    var stopDesc = $(current).closest("tr").find('td:eq(17)').text();
    var billing = $(current).closest("tr").find('td:eq(19)').text();
    var empName = $(current).closest("tr").find('td:eq(23)').text();
    var arrivaldate = $(current).closest("tr").find('td:eq(8)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(9)').text();
    var departuredate = $(current).closest("tr").find('td:eq(10)').text();
    var departuretime = $(current).closest("tr").find('td:eq(11)').text();
    var physical = $(current).closest("tr").find('td:eq(25)').text();
    var Machine = $(current).closest("tr").find('td:eq(24)').text();
    var DutyHourSetting = $(current).closest("tr").find('td:eq(26)').text();
    var isMBCBudelCountRequired = $(current).closest("tr").find('td:eq(27)').text();
    var reasonid = $(current).closest("tr").find('td:eq(28)').text();
    var remark = $(current).closest("tr").find('td:eq(29)').text();

    $("#lblStopName").text(stopName);
    $("#lblStopDesc").text(stopDesc);
    $("#lblBillingCus").text(billing);
    $("#lblEmpName").text(empName);

    //--Add MBC DataEntry
    if (arrivaldate !== "" && departuredate !== "" && reasonid === "") {

        //--- Add Data Entry
        $("#tblArrivalCancel").removeClass("hdndisplayData");
        $("#tblArrival1").removeClass("hdndisplayData");
        $("#tblArrival2").removeClass("hdndisplayData");
        $("#tblArrivalCancel").addClass("hdndisplayData");
        $("#hdntxtSubmitFlag").val("Add");

        $("#txtArrivalDate").val(arrivaldate);
        $("#txtArrivalTime").val(arrivalTime);
        $("#txtDepartureDate").val(departuredate);
        $("#txtDepartureTime").val(departuretime);
        $("#txtBundlePhysical").val(physical);
        $("#txtBundleMachine").val(Machine);
        $("#txtDataEntryRemark").val(remark);
    }
    if (arrivaldate === '' && departuredate === '' && reasonid !== '')
    {
        //--- cancel Statement
        $("#tblArrivalCancel").removeClass("hdndisplayData");
        $("#tblArrival1").removeClass("hdndisplayData");
        $("#tblArrival2").removeClass("hdndisplayData");
        $("#submitCancelMBCDataEntry").removeClass("hdndisplayData");
        $("#tblArrival1").addClass("hdndisplayData");
        $("#tblArrival2").addClass("hdndisplayData");
        $("#submitCancelMBCDataEntry").addClass("hdndisplayData");
        $("#hdntxtSubmitFlag").val("Cancel");

        $('#ddlRejectedReason').val(reasonid);
        $("#txtCancelDataEntryRemark").val(remark);
    }

    $("#hdnDailyrunmbcheaderid").val(Dailyrunmbcheaderid);
    $("#hdnDailyrunmbcid").val(Dailyrunmbcid);
    $("#hdnDutyHourSetting").val(DutyHourSetting);
    $("#hdnisMBCBudelCountRequired").val(isMBCBudelCountRequired);
}

function cancelMBCDataEntry(current)
{
    $("#txtDateTimeFor").text("");
    $("#tblArrivalCancel").removeClass("hdndisplayData");
    $("#submitCancelMBCDataEntry").removeClass("hdndisplayData");
    $("#tblArrival1").removeClass("hdndisplayData");
    $("#tblArrival2").removeClass("hdndisplayData");
    $("#tblArrival1").addClass("hdndisplayData");
    $("#tblArrival2").addClass("hdndisplayData");
    $("#hdntxtSubmitFlag").val("Cancel");
    $("#tbodyMBCDataEntry tr").removeClass("activeTr");
    $("#tbodyDataEntryFinalList tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcheaderid = $(current).closest("tr").find('td:eq(1)').text();
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(2)').text();
    var stopName = $(current).closest("tr").find('td:eq(18)').text();
    var stopDesc = $(current).closest("tr").find('td:eq(19)').text();
    var billing = $(current).closest("tr").find('td:eq(21)').text();
    var empName = $(current).closest("tr").find('td:eq(23)').text();

    $("#lblStopName").text(stopName);
    $("#lblStopDesc").text(stopDesc);
    $("#lblBillingCus").text(billing);
    $("#lblEmpName").text(empName);
    $("#ddlRejectedReason").val();
    $("#hdnDailyrunmbcheaderid").val(Dailyrunmbcheaderid);
    $("#hdnDailyrunmbcid").val(Dailyrunmbcid);
}

function submitCancelMBCDataEntry_Data() {
    var dailyrunmbcheaderid = $("#hdnDailyrunmbcheaderid").val();
    var dailyrunmbcid = $("#hdnDailyrunmbcid").val();
    var reasonid = $("#ddlRejectedReason option:selected").val();
    var remarks = $("#txtCancelDataEntryRemark").val().trim();

    if (reasonid === "" || reasonid === null || reasonid === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }
    if (remarks === "" || remarks === null || remarks === undefined) {
        swal("Empty Field", "Please enter Remark", "error");
        return false;
    }

    var dataEntry = {};
    dataEntry.dailyrunmbcheaderid = dailyrunmbcheaderid;
    dataEntry.dailyrunmbcid = dailyrunmbcid;
    dataEntry.reasonid = reasonid;
    dataEntry.remarks = remarks;

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/submitCancelMBCDataEntry_Data',
        data: '{dataEntry: ' + JSON.stringify(dataEntry) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retStatus === "Failed") {
                swal("Error", retMessage, "error");
            }
            if (results.retStatus === "SUCCESS") {
                swal("Success", retMessage, "success");
                SearchMBC_DataEntry();
            }

            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


function clearValue() {
    $("#txtDateTimeFor").text('');
    $("#txtArrivalDate").val('');
    $("#txtArrivalTime").val('');
    $("#txtDepartureDate").val('');
    $("#txtDepartureTime").val('');
    $("#txtBundlePhysical").val('');
    $("#txtBundleMachine").val('');
    $("#txtDataEntryRemark").val('');
    $("#ddlRejectedReason").val('');
    $("#txtCancelDataEntryRemark").val('');
}

function ArrivalTime(current) {
    var vstartTime = document.getElementById("txtArrivalTime").value;
    var vendTime = document.getElementById("txtDepartureTime").value.trim();
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime").value = "";
            document.getElementById("txtDepartureTime").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}

function DepartureDate(current) {
    $('#txtDepartureTime').val('');
}

function DepartureTime(current) {
    var ArrivalDate = $('#txtArrivalDate').val().split("-").reverse().join("/");
    var DepartureDate = $('#txtDepartureDate').val().split("-").reverse().join("/");
    //var aFormat = forMatDate(ArrivalDate);
    //var dFormat = forMatDate(DepartureDate);
    var ArTime = ArrivalDate + " " + $('#txtArrivalTime').val();
    var DeTime = DepartureDate + " " + $('#txtDepartureTime').val();
    var startTime1 = new Date(ArTime);
    var endTime1 = new Date(DeTime);


    var startTime = startTime1.getTime();
    var endTime = endTime1.getTime();

    //var vstartTime = document.getElementById("txtArrivalTime").value;
    //var vendTime = document.getElementById("txtDepartureTime").value;

    //var startTime = vstartTime.replace(':', '');
    //var endTime = vendTime.replace(':', '');

    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}

function calculateDutyHourSetting() {
    var Arrival = $('#txtArrivalDate').val();
    var Departure = $('#txtDepartureDate').val();
    var ArrivalDate = forMatDate(Arrival);
    var DepartureDate = forMatDate(Departure);
    //var aFormat = forMatDate(ArrivalDate);
    //var dFormat = forMatDate(DepartureDate);
    var ArTime = ArrivalDate + " " + $('#txtArrivalTime').val();
    var DeTime = DepartureDate + " " + $('#txtDepartureTime').val();

    //var startTime = new Date('2012/10/09 09:10');
    //var endTime = new Date('2012/10/09 17:40');
    var startTime = new Date(ArTime);
    var endTime = new Date(DeTime);
    var difference = endTime.getTime() - startTime.getTime(); 
    var mins = Math.round(difference / 60000);

    //var date1 = new Date($('#txtArrivalDate').val() + " " + $('#txtArrivalTime').val()).getTime();
    //var date2 = new Date($('#txtDepartureDate').val() + " " + $('#txtDepartureTime').val()).getTime();
    //var msec = date2 - date1;
    //var mins = Math.floor(msec / 60000);
    var hrs = Math.floor(mins / 60);
    //var days = Math.floor(hrs / 24);
    //var yrs = Math.floor(days / 365);
    mins = mins % 60;
    if (isNaN(hrs)) {
        swal("Empty Field", "Please Select Time", "error");
        return false;
    }
    else if (mins === 0)
    {
        //mins = "00";
        var tst1 = 'Your Total Duty Hours is -> ' + hrs + ' hours : ' + mins + ' minutes';
        $("#txtDateTimeFor").text(tst1);
        var workHours1 = hrs + '.00';
        $("#hdnCalculateHours").val(workHours1);
    }
    else {
        var tst = 'Your Total Duty Hours is -> ' + hrs + ' hours : ' + mins + ' minutes';
        $("#txtDateTimeFor").text(tst);
        var workHours = hrs + '.' + mins;
        $("#hdnCalculateHours").val(workHours);
    }
}


function forMatDate(date)
{
    var newDate = "";
    if (date.indexOf('/') > -1) {
        newDate = date.split("/").reverse().join("/");
    }
    if (date.indexOf('-') > -1) {
        newDate = date.split("-").reverse().join("/");
    }
    var dNow = new Date(newDate);
    var dd = dNow.getDate();
    var mm = dNow.getMonth() + 1;
    var yyyy = dNow.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    var today = yyyy + '/' + mm + '/' + dd;

    return today;
}


//$("#textbox1").attr("disabled", "disabled"); 
//$("#textbox1").removeAttr("disabled"); 




//<nav class="navbar navbar-default navbar-fixed-top">
//    <div class="container-fluid">
//        <div class="navbar-header" style="margin-right:1em">
//            <button type="button" class="navbar-toggle collapsed" data-toggle="collapse" data-target="#navbar" aria-expanded="false" aria-controls="navbar">
//                <span class="sr-only">Toggle navigation</span>
//                <span class="icon-bar"></span>
//                <span class="icon-bar"></span>
//                <span class="icon-bar"></span>
//            </button>
//            <button type="button" class="navigationBar is-closed animated fadeInLeft" data-toggle="offcanvas"> <span class="hamb-top box-shadow"></span> <span class="hamb-middle box-shadow"></span> <span class="hamb-bottom box-shadow"></span> </button>
//        </div>
//        <div id="navbar" class="navbar-collapse collapse">
//            <ul class="nav navbar-nav">
//                <li class="active"><a href="#">Home</a></li>
//                <li><a href="#">About</a></li>
//                <li><a href="#">Contact</a></li>
//                <li class="dropdown">
//                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-haspopup="true" aria-expanded="false">Dropdown <span class="caret"></span></a>
//                    <ul class="dropdown-menu">
//                        <li><a href="#">Action</a></li>
//                        <li><a href="#">Another action</a></li>
//                        <li><a href="#">Something else here</a></li>
//                        <li role="separator" class="divider"></li>
//                        <li class="dropdown-header">Nav header</li>
//                        <li><a href="#">Separated link</a></li>
//                        <li><a href="#">One more separated link</a></li>
//                    </ul>
//                </li>
//            </ul>
//            <ul class="nav navbar-nav navbar-right">
//                <li><a href="../navbar/">Default</a></li>
//                <li><a href="../navbar-static-top/">Static top</a></li>
//                <li class="active"><a href="./">Fixed top <span class="sr-only">(current)</span></a></li>
//            </ul>
//        </div>
//    </div>
//</nav>