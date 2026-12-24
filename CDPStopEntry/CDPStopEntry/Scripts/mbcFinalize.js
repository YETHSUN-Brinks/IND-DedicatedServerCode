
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

function SearchMBCFinalize()
{
    var branchid = $('#ddlMBCBranch option:selected').val();
    var billtocustomerid = $("#ddlMBCBillingCustomer option:selected").val();
    var servicecustomerid = $("#ddlMBCCustomer option:selected").val();
    var rundate = $("#txtMBCRunDate").val();
    var dataEntryStatus = $('#ddlEntryStatus option:selected').val();
    var dailyrunmbcheaderid = $("#hdntxtDailyrunmbcheaderid").val();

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
    SearchMBCFinalize_Data(branchid, billtocustomerid, servicecustomerid, rundate, dataEntryStatus, dailyrunmbcheaderid);
}

function clearhdnData()
{
    $("#hdnBranchID").val('');
    $("#hdnBillingCustomerid").val('');
    $("#hdnServicecustomerid").val('');
    $("#hdndataEntryStatus").val('');
    $("#hdnMBCRunDate").val('');
}

function SearchMBCFinalize_Data(branchid, billtocustomerid, servicecustomerid, rundate, dataEntryStatus, dailyrunmbcheaderid) {
    clearhdnData();
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.servicecustomerid = servicecustomerid;
    CdpStop.rundate = rundate;
    CdpStop.dataEntryStatus = dataEntryStatus;
    CdpStop.dailyrunmbcheaderid = dailyrunmbcheaderid;
    $("#hdnBranchID").val(branchid);
    $("#hdnBillingCustomerid").val(billtocustomerid);
    $("#hdnServicecustomerid").val(servicecustomerid);
    $("#hdnMBCRunDate").val(rundate);
    $("#hdndataEntryStatus").val(dataEntryStatus);
    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/MBC/SearchMBCFinalize',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var rundates = $("#hdnMBCRunDate").val();
            var result = JSON.parse(response);
            var finalizeList = result.finalizeList;
            var EMPList = result.EMPList;
            $("#hdntxtDailyrunmbcheaderid").val(result.dailyrunmbcheaderid);
            $("#tdRunDateFinalize").text(rundates);
            if (finalizeList.length !== 0) {
                $("#tbodyFinalizeDetails").empty();
                for (var r = 0; r < finalizeList.length; r++) {
                    var mbcemployeeid = finalizeList[r].mbcemployeeid;
                    var DataEntryStatus = finalizeList[r].DataEntryStatus;
                    var dataentryfrom = finalizeList[r].dataentryfrom;
                    var bind12 = "";
                    bind12 += '<tr>';
                    if (dataentryfrom === "PDA") {
                        bind12 += '<td><a href="#" class="btnsm" title="Cancel" onclick="imageMBCFinalize(this)"><i class="fa fa-image"></i></a></td>';
                    }
                    else{
                        bind12 += '<td>-</td>';
                    }
                    bind12 += '<td class="hdndisplayData">' + finalizeList[r].mbcroleid + '</td> <td class="hdndisplayData">' + mbcemployeeid + '</td> <td class="hdndisplayData">' + finalizeList[r].billtocustomerid + '</td> <td class="hdndisplayData">' + finalizeList[r].customerid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + finalizeList[r].branchid + '</td><td class="hdndisplayData">' + finalizeList[r].dailyrunmbcheaderid + '</td><td class="hdndisplayData">' + finalizeList[r].dailyrunmbcid + '</td><td class="hdndisplayData">' + finalizeList[r].stopid + '</td><td class="hdndisplayData">' + finalizeList[r].rundate + '</td><td>' + finalizeList[r].billtocustomer + '</td><td>' + finalizeList[r].customername + '</td>';
                    bind12 += '<td>' + finalizeList[r].branchname + '</td><td>' + finalizeList[r].stopname + '</td><td>' + finalizeList[r].stopdesc + '</td><td>' + finalizeList[r].mbcrole + '</td><td>' + DataEntryStatus + '</td>';
                    var ddlEmployee = "ddlEmployee_" + r;
                    bind12 += '<td> <select id="' + ddlEmployee + '" name="select" style="width:100%"><option value="">--Select--</option></select></td></tr>';
                    var filteredValue = EMPList.filter(function (item) {
                        return item.employeerole === finalizeList[r].mbcrole;
                    });
                    $("#tbodyFinalizeDetails").append(bind12);
                    if (filteredValue.length > 0) {
                        if (filteredValue.length > 0) {
                            $("#" + ddlEmployee + "").empty();
                            var options1 = "<option value=''>--Select--</option>";
                            $("#"+ ddlEmployee + "").append(options1);
                            for (var a = 0; a < filteredValue.length; a++) {
                                var EMPid = filteredValue[a].employeeid;
                                var bill1 = "";
                                bill1 = '<option value="' + EMPid + '">' + filteredValue[a].employeename + '</option>';
                                $("#" + ddlEmployee + "").append(bill1);
                               
                                if (mbcemployeeid == EMPid)
                                {
                                    //alert('Yes');
                                    $("#" + ddlEmployee + "").val(mbcemployeeid);
                                }

                            }
                            
                        }
                        else {
                            $("#" + ddlEmployee + "").empty();
                            var options01 = "<option value=''>--Select--</option>";
                            $("#" + ddlEmployee + "").append(options01);
                        }
                        if (DataEntryStatus === "Completed") {
                            $("#" + ddlEmployee + "").prop("disabled", true);
                        }
                        else if (DataEntryStatus === "Cancelled") {
                            $("#" + ddlEmployee + "").prop("disabled", true);
                        }
                    }
                }
            }
            else {
                $("#tbodyFinalizeDetails").empty();
                var emptyRoute = '<tr> <td colspan="8" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyFinalizeDetails").append(emptyRoute);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                InvalidSession();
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


function SubmitMBCFinalize_Data() {
    var Dailyrunmbcheaderid = $("#hdntxtDailyrunmbcheaderid").val();
    var branchid = "";
    var rundate = "";       
    var employeeid = "";
    var contents = {},
        duplicates = false;
    var finalizeList = new Array();
    $("#tbodyFinalizeDetails tr").removeClass("emptyField");
    $('#tbodyFinalizeDetails tr').each(function () {
        var currentRow = $(this).closest("tr");
        var dataentrystatus = currentRow.find("td:eq(16)").text().trim();
        //if (dataentrystatus !== "Completed" && dataentrystatus !== "Cancelled") {
        if (dataentrystatus !== "Cancelled") {
            var finalize = {};
            branchid = currentRow.find("td:eq(5)").text().trim();
            rundate = currentRow.find("td:eq(9)").text().trim();
            employeeid = currentRow.find("td:eq(17) select").val().trim();
            finalize.stopid = currentRow.find("td:eq(8)").text().trim();
            finalize.dailyrunmbcheaderid = currentRow.find("td:eq(6)").text().trim();
            finalize.dailyrunmbcid = currentRow.find("td:eq(7)").text().trim();
            finalize.dataentrystatus = dataentrystatus;
            var tdContent = employeeid;
            if (contents[tdContent]) {
                duplicates = true;
                var trDDLEmployee = currentRow.find("td:eq(17) select").attr('id');
                $("#" + trDDLEmployee + "").val('');
                $(this).closest("tr").addClass("emptyField");
                return false;
            }
            contents[tdContent] = true;

            //if (employeeid === "" && dataentrystatus === "Cancelled") {
            //    //--- Do Nothing
            //}
            //else if (employeeid === "" && dataentrystatus !== "Completed") {
            //    //--- Do Nothing
            //}
            if (employeeid === "") {
                $(this).closest("tr").addClass("emptyField");
                return false;
            }
            else {
                $(this).closest("tr").removeClass("emptyField");
                finalize.employeeid = employeeid;
            }
            finalizeList.push(finalize);
        }
    });

    if (finalizeList.length === 0) {
        swal("Empty", "No Record For Finalize", "info");
        return false;
    }
    if (employeeid === "") {
        //$(this).closest("tr").addClass("emptyField");
        swal("Empty Field", "Please select Employee", "error");
        return false;
    }
    if (duplicates === true)
    {
        swal("Dublicate Field", "Dublicate Employee", "error");
        return false;
    }
    var finalizeData = {};
    finalizeData.rundate = rundate;
    finalizeData.branchid = branchid;
    finalizeData.Dailyrunmbcheaderid = Dailyrunmbcheaderid;
    finalizeData.MBCStopsList = finalizeList;

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/SubmitMBCFinalize_Data',
        data: '{finalizeData: ' + JSON.stringify(finalizeData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retStatus === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            if (results.retStatus === "SUCCESS") {
                swal("Success", retMessage, "success");
                var dailyrunmbcheaderid = $("#hdntxtDailyrunmbcheaderid").val();
                var branchid =$("#hdnBranchID").val();
                var billtocustomerid = $("#hdnBillingCustomerid").val();
                var servicecustomerid =$("#hdnServicecustomerid").val();
                var rundate = $("#hdnMBCRunDate").val();
                var dataEntryStatus =$("#hdndataEntryStatus").val();
                SearchMBCFinalize_Data(branchid, billtocustomerid, servicecustomerid, rundate, dataEntryStatus, dailyrunmbcheaderid);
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

function isValidScratch(evt) {
    var txt = String.fromCharCode(evt.which);
    var scratchcard_isalphanumeric = $("#hdnscratchcard_isalphanumeric").val();
    if (scratchcard_isalphanumeric === "1") {
        if (!txt.match(/[0-9a-zA-Z]/)) {
            return false;
        }
    }
    else if (scratchcard_isalphanumeric === "0") {
        if (!txt.match("[0-9.]")) {
            return false;
        }
    }
}
function isValidDep(evt) {
    var txt = String.fromCharCode(evt.which);
    var depslip_isalphanumeric = $("#hdndepslip_isalphanumeric").val();
    if (depslip_isalphanumeric === "1") {
        if (!txt.match(/[0-9a-zA-Z]/)) {
            return false;
        }
    }
    else if (depslip_isalphanumeric === "0") {
        if (!txt.match("[0-9.]")) {
            return false;
        }
    }
}
function isValidSeal(evt) {
    var txt = String.fromCharCode(evt.which);
    var depslip_isalphanumeric = $("#hdnSealNO_isalphanumeric").val();
    if (depslip_isalphanumeric === "0") {
        if (!txt.match("[0-9.]")) {
            return false;
        }
    }
}

function checkDepositeSlip(currentID) {
    var depslip_minimum_legth = $("#hdndepslip_minimum_legth").val();
    var depslip_maximum_legth = $("#hdndepslip_maximum_legth").val();
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Dep-Slip No.", "error");
        $("#" + currentID).val('');
        return false;
    }
    if (charLength > depslip_maximum_legth) {
        swal("Error", 'Dep-Slip No Length is not valid, maximum ' + depslip_maximum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, depslip_maximum_legth));
        return false;
    }
    if (charLength < depslip_minimum_legth) {
        swal("Error", 'Dep-Slip No Length is not valid, minimum ' + depslip_minimum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, depslip_minimum_legth));
        return false;
    }
}
function checkSealNo(currentID) {
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Seal No.", "error");
        $("#" + currentID).val('');
        return false;
    }
}

function checkScratchCard(currentID) {
    var scratchcard_minimum_legth = $("#hdnscratchcard_minimum_legth").val();
    var scratchcard_maximum_legth = $("#hdnscratchcard_maximum_legth").val();
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Scratch Card No.", "error");
        $("#" + currentID).val('');
        return false;
    }
    if (charLength < scratchcard_minimum_legth) {
        swal("Error", 'Scratch Card Length is not valid, minimum ' + scratchcard_minimum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, scratchcard_minimum_legth));
        return false;
    }
    if (charLength > scratchcard_maximum_legth) {
        swal("Error", 'Scratch Card Length is not valid, maximum ' + scratchcard_maximum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, scratchcard_maximum_legth));
        return false;
    }
}



function ArrivalTime1(current) {
    var vstartTime = document.getElementById("txtArrivalTime1").value;
    var vendTime = document.getElementById("txtDepartureTime1").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime1").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime1(current) {
    var vstartTime = document.getElementById("txtArrivalTime1").value;
    var vendTime = document.getElementById("txtDepartureTime1").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime1").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTime2(current) {
    var vstartTime = document.getElementById("txtArrivalTime2").value;
    var vendTime = document.getElementById("txtDepartureTime2").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime2").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime2(current) {
    var vstartTime = document.getElementById("txtArrivalTime2").value;
    var vendTime = document.getElementById("txtDepartureTime2").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime2").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTime3(current) {
    var vstartTime = document.getElementById("txtArrivalTime3").value;
    var vendTime = document.getElementById("txtDepartureTime3").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime3").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime3(current) {
    var vstartTime = document.getElementById("txtArrivalTime3").value;
    var vendTime = document.getElementById("txtDepartureTime3").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime3").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}

function imageMBCFinalize(current) {
    $("#tbodyFinalizeDetails tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(7)').text();

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/getImagePathDetails',
        data: '{Dailyrunmbcid:"' + Dailyrunmbcid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#tbodyMBCFinalizeImage").empty();
            if (imageFile.length !== 0) {
                $("#MBCFinalizeImage").removeClass("md-show");
                $("#MBCFinalizeImage").addClass("md-show");
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunmbcid + '</td><td>' + imageFile[s].capturedon + '</td>';
                    bind2 += '<td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> <td>' + imageFile[s].phototype + '</td></tr> ';
                    $("#tbodyMBCFinalizeImage").append(bind2);
                }
            }
            else {
                $("#tbodyMBCFinalizeImage").empty();
                var emptyRoute1 = '<tr><td colspan="4" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyMBCFinalizeImage").append(emptyRoute1);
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

//SELECT DATEDIFF(day, '2017/08/05', '2017/08/25') AS DateDiff;

///1 2 2 ddmmyy 2 9 
//$("#textbox1").attr("disabled", "disabled"); 
//$("#textbox1").removeAttr("disabled"); 