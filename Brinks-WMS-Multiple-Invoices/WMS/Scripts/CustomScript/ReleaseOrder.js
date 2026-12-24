$(document).ready(function () {
    debugger;
    //$.ajax({
    //    type: "GET",
    //    url: './GetTableCount',
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    success: function (response5) {
    //        debugger
    //        if (response5 != null) {
    //            var shipemntCount = JSON.parse(response5[0]);
    //            var ReleaseCount = JSON.parse(response5[1]);
    //            var DeliveryCount = JSON.parse(response5[2]);
    //            debugger;
    //            //$("#lblshipment_count").text(shipemntCount[0].ShipmentCount);
    //            //$("#lblrelase_count").text(ReleaseCount[0].ReleaseCount);
    //            //$("#lbldelivery_count").text(DeliveryCount[0].DeliveryCount);
    //            if (shipemntCount[0].ShipmentCount == 0) {
    //                $("#lblshipmentcount").text(0);
    //            } else {
    //                $("#lblshipmentcount").text(shipemntCount[0].ShipmentCount);
    //            }
    //            if (ReleaseCount[0].ReleaseCount == 0) {
    //                $("#lblrelasecount").text(0);
    //            }
    //            else {
    //                $("#lblrelasecount").text(ReleaseCount[0].ReleaseCount);
    //            }
    //            if (DeliveryCount[0].DeliveryCount == 0) {
    //                $("#lbldeliverycount").text(0);
    //            }
    //            else {
    //                $("#lbldeliverycount").text(DeliveryCount[0].DeliveryCount);
    //            }

    //        }
    //    },
    //    error: function (response5) {

    //    }
    //});

    $("#deliveryOut_Tab").kendoTabStrip({
        animation: {
            open: {
                effects: "fadeIn"

            }

        }
    });

    $("#DivROProblamatic").hide();

    $("#btnROExcelUpload").on('click', function () {
        var checkSession = funCheckSession();
        if (checkSession == 'false') {
            debugger
            var fileUpload = $("#ROfiles");

            if (fileUpload[0].files.length == 0) {
                alert("Please select document");
                //swal({
                //    title: "<small style=\"color: #000000;\"> Please select document</small>",
                //    customClass: 'swal-wide',
                //    html: true

                //});
                return false;
            }
            debugger
            var validExts = new Array(".xlsx", ".xls");
            fileExt = fileUpload[0].value.substring(fileUpload[0].value.lastIndexOf('.'));
            if (validExts.indexOf(fileExt) < 0) {
                alert("Invalid file selected, valid files are of " +
                    validExts.toString() + " types.");
                return false;
            }
            //var data= $(".ROFile")["0"].attr('docType');
            // var files = fileUpload.files;
            // Create FormData object    
            var formData = new FormData();
            var count = 0;
            var docData = [];

            var ROID = $("#releaseorder_Guid").val();
            var shipmentid = $("#shipmentid_Guid").val();
            var hawbid = $("#hawbid_Guid").val();
            // Looping over all files and add it to FormData object    
            for (var i = 0; i < fileUpload.length; i++) {
                formData.append("RO_Guid", ROID);
                formData.append("shipmentid_Guid", shipmentid);
                formData.append("hawbid_Guid", hawbid);
                formData.append("files", fileUpload[0].files[i]);
            }
            $.ajax({
                url: './importROExcelData',
                type: "POST",
                dataType: "json",
                //contentType: 'multipart/form-data',
                contentType: false, // Not to set any content header    
                processData: false, // Not to process data    
                data: formData,
                async: false,
                success: function (result) {
                    debugger
                    var total = 0;
                    //bind document details
                    if (result == "No rows in excel") {
                        alert("Please insert data in excel");
                    }
                    else if (result == "Uploaded Excel File is not in proper format.") {
                        alert("Uploaded Excel File is not in proper format.");
                    }
                    else if (result == "Uploaded Excel File is not correct") {
                        alert("Uploaded Excel File is not correct");
                    }
                    else if (result == "Please Upload Excel file") {
                        alert("Please Upload Excel file");
                    }
                    else {
                        var data = JSON.parse(result);
                        var ProblematicData = [];
                        var NonProblematicData = [];
                        if (data.length != 0) {
                            for (var i = 0; i < data.length; i++) {
                                if (data[i].isproblematic) {
                                    ProblematicData.push(data[i]);
                                }
                                else {

                                    var details = {
                                        packinglistid: data[i].packinglistid_Guid,
                                        shipmentid_Guid: data[i].shipmentid_Guid,
                                        hawbid_Guid: data[i].hawbid_Guid,
                                        barno: data[i].barno,
                                        weight: data[i].weight,
                                        brand: data[i].brand,
                                        boxmark: data[i].boxmark,
                                        //weight_UOM_Guid: data[i].weighttype_Guid,
                                        fineness: data[i].fineness,
                                        statusid: 2,
                                        dbStatus: "inserted",
                                        action: "UPDATE",
                                    }
                                    total += Number(parseFloat(data[i].weight));
                                    NonProblematicData.push(details);
                                }
                            }
                        }
                        $("#TotalCount").text("Total Records: " + data.length);
                        $("#NonProblematicCount").text("NonProblematic data count: " + NonProblematicData.length);
                        $("#ProblematicCount").text("Problematic data count: " + ProblematicData.length);

                        //alert("Total of " + data.length + "records." + ProblematicData.length + " is ProblematicData which is shown in table and " + NonProblematicData.length + " is NonProblematic Data");
                        //swal({
                        //    title: "<small style=\"color: #000000;\">Total of " + data.length + "records." + ProblematicData.length + " is ProblematicData which is shown in table and " + NonProblematicData.length + " is NonProblematic Data which is saved Successfully </small>",
                        //    customClass: 'swal-wide',
                        //    html: true
                        //});

                        var grdpackinglistExcel = $("#grdROpackinglistExcel").data("kendoGrid");
                        grdpackinglistExcel.dataSource.data(ProblematicData);

                        if (NonProblematicData.length != 0) {
                            var grdpackinglist = $("#grdselectedROpackinglist").data("kendoGrid");
                            if (grdpackinglist.dataSource.data().length !== 0) {
                                for (i = 0; i <= grdpackinglist.dataSource.data().length - 1; i++) {

                                    var list1 = {
                                        packinglistid: grdpackinglist.dataSource.data()[i].packinglistid,
                                        shipmentid_Guid: grdpackinglist.dataSource.data()[i].shipmentid_Guid,
                                        hawbid_Guid: grdpackinglist.dataSource.data()[i].hawbid_Guid,
                                        barno: grdpackinglist.dataSource.data()[i].barno,
                                        weight: grdpackinglist.dataSource.data()[i].weight,
                                        brand: grdpackinglist.dataSource.data()[i].brand,
                                        boxmark: grdpackinglist.dataSource.data()[i].boxmark,
                                        fineness: grdpackinglist.dataSource.data()[i].fineness,
                                        statusid: grdpackinglist.dataSource.data()[i].statusid
                                    };
                                    NonProblematicData.push(list1);
                                    total += Number(parseFloat(grdpackinglist.dataSource.data()[i].weight));
                                }
                            }
                            grdpackinglist.dataSource.data(NonProblematicData);
                            $(".ROTotalQty").text(NonProblematicData.length);
                            $(".ROTotalweight").text(total);

                            //Remove that row from another grid
                            var grdROpackinglist = $("#grdROpackinglist").data("kendoGrid");
                            grdROpackinglist.dataSource.remove(NonProblematicData);
                        }
                        $("#DivROProblamatic").show();
                    }
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
            //debugger;
            //if ($(".k-file-name").val() == "") {
            //    alert("error.");
        } //}
    });

    //packinlist import code
    var ROPackingListExport = $("#ROPackingListExport");
    $("#btnROImport").click(function () {
        var checkSession = funCheckSession();
        if (checkSession == 'false') {
            debugger
            $("#ROfiles").val('');
            $("#TotalCount").text('');
            $("#NonProblematicCount").text('');
            $("#ProblematicCount").text('');
            $("#DivROProblamatic").hide();
            var grdpackinglistExcel = $("#grdROpackinglistExcel").data("kendoGrid");
            grdpackinglistExcel.dataSource.data([]);
            ROPackingListExport.data("kendoWindow").center().open();
        }
    });
    ROPackingListExport.kendoWindow({
        modal: true,
        width: "1200px",
        height: "500px",
        title: "Packing List",
        visible: false,
        actions: [
            //"Minimize",
            //"Maximize",
            "Close"
        ],

    });

    // $("#btnContDO").hide();
    $("#btnROSaveAndApproved").hide();
    $("#btnROApproved").hide();
    $("#btnrejectRO").hide();

    //$("#btnContDO").click(function () {
    //    debugger
    //    var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
    //    var selectedItem = entityGrid.dataItem(entityGrid.select());
    //    $.ajax({
    //        type: "POST",
    //        url: "./openDOformRelaseOrderpage",
    //        dataType: "json",
    //        contentType: "application/json",
    //        data: JSON.stringify({ shipmentId: selectedItem.shipmentid_Guid }),
    //        success: function (response) {
    //            debugger
    //            var deliverygrd = $("#grddeliverycreate").data("kendoGrid");
    //            deliverygrd.dataSource.data([]);
    //            deliverygrd.dataSource.data(response.Data);
    //            deliverygrd.select($("tr:first", deliverygrd.tbody));
    //            $("#btn_DoSave").show();//save as draft
    //            $("#btn_DoSubmit").show();//Submit
    //            $("#btn_DoApproved").hide();//approved
    //            $("#btn_DoFinalized").hide();//save and approved
    //            $("#myDeliverOrder").modal('show');
    //        },
    //        error: function (response) {
    //            //alert("Contact To Admin");
    //            swal({
    //                title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
    //                customClass: 'swal-wide',
    //                html: true

    //            });
    //        }
    //    });
    //});



    $("#btnROclose").click(function () {
        var checkSession = funCheckSession();
        if (checkSession == 'false') {
            $(':input').not(':button, :submit, :reset, :checkbox, :radio').val(null);
            $(':checkbox, :radio').prop('checked', false);
            //var a = $("#OwnerConsignee").data("kendoWindow");
            //a._closing = false;
            $('#ReleaseOrderGrid').data('kendoGrid').dataSource.read();
            $('#ReleaseOrderGrid').data('kendoGrid').refresh();
            $("#myRORequestModal").modal('hide');
            $('#ddlROstatus').data('kendoDropDownList').value([]);
            $('#ddlBranch').data('kendoDropDownList').value([]);
            //location.reload();
        }
    });

    //Show shipment details
    $("#btnViewROShipment").click(function () {
        debugger;
        var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        // var id = 'A8733DEB-C419-4F32-B5C1-B31A3D912978';
        if (selectedItem != null) {

            $.ajax({
                url: "../Shipment/getShipmentDetails",
                type: "POST",
                data: { shipmentID: selectedItem.shipmentid_Guid },
                dataType: "json",
                success: function (response) {
                    debugger;
                    //bind commodity details
                    var commodityDetails = JSON.parse(response[2]);
                    debugger
                    var multi = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
                    //var multiselect = $("#ddlcommodityTypegrp").kendoMultiSelect();
                    var selectedProducts = [];
                    //  console.log(multiDataItems);
                    for (var i = 0; i < commodityDetails.length; i++) {

                        var guid = commodityDetails[i].commodityid;
                        selectedProducts.push(guid);
                    }
                    //   var d= multiselect[0].value();
                    multi.value(selectedProducts);
                    // multi.dataSource.data(selectedProducts);

                    //bind flight id
                    var flightDetails = JSON.parse(response[1]);
                    var flist = '';
                    var ftext = '';
                    for (var i = 0; i < flightDetails.length; i++) {

                        flist += flightDetails[i].flight_Guid + ' ';
                        ftext += flightDetails[i].flightno + ' ';

                        //var fobj = {
                        //    Guid: fgrid[i].Guid
                        //};
                        //flist.push(fobj);
                    }
                    $("#txtflight").val(ftext);
                    $("#hdnflightguid").val(flist);
                    // $("#txtflight").val(flightDetails[0].flightno);
                    // $("#hdnflightguid").val(flightDetails[0].flight_Guid);
                    //bind shipment header details
                    var shipmentHeader = JSON.parse(response[0]);
                    $("#shipmentid").val(shipmentHeader[0].shipmentid);
                    $("input[name=SelectedModeTransfers][value='" + shipmentHeader[0].modeoftransportid_Guid + "']").prop("checked", true);
                    $("input[name=Selectedshipmentype][value='" + shipmentHeader[0].shipmenttypeid_Guid + "']").prop("checked", true);
                    $("input[name=Selectedshipmentcontrol][value='" + shipmentHeader[0].shipmentcontroller_Guid + "']").prop("checked", true);
                    $("#txtmawabno").val(shipmentHeader[0].mawbno);
                    $("#scheduledate").val(convertISTDate(new Date(shipmentHeader[0].schedule_arrival_date)));
                    $("#ExeDate").val(convertISTDate(new Date(shipmentHeader[0].executiondate)));
                    $("#txtRequester").val(shipmentHeader[0].shipper_name);
                    $("#hdnshipperGuid").val(shipmentHeader[0].shipper_customer_Guid);
                    $("#txtOrigineSitename").val(shipmentHeader[0].originsite_name);
                    $("#hdnpickupsitecode").val(shipmentHeader[0].origin_site_Guid);
                    $("#hdnconsignee").val(shipmentHeader[0].consignee_customer_Guid);
                    $("#txtconsignee_customer_id").val(shipmentHeader[0].consignee_name);
                    $("#txtportclearence").val(shipmentHeader[0].port_of_clearance_name);
                    $("#ddlcommoditygrp").data('kendoDropDownList').value(shipmentHeader[0].commoditygroup_Guid);
                    //  $("#ddlcommodityTypegrp").data('kendoDropDownList').value(commodityDetails[0].commodityid);
                    $("#hdn_port_code").val(shipmentHeader[0].port_of_clearance_site_Guid);
                    $("#txtofflinedestination").val(shipmentHeader[0].OfflineSite_name);
                    $("#hdn_Offline_code").val(shipmentHeader[0].OfflineSite_Guid);
                    $("#txtNoOFPackages").val(shipmentHeader[0].number_of_pallet);
                    $("#txtgrosswt").val(shipmentHeader[0].grossweight);
                    $("#txtTrackingNo").val(shipmentHeader[0].trackingno_BITS);
                    $("#txtnetwt").val(shipmentHeader[0].netweight);
                    $("#txtqty").val(shipmentHeader[0].no_of_quantity);
                    $("#txtInvoiceNo").val(shipmentHeader[0].invoiceno);
                    $("#invoice_date").val(convertISTDate(new Date(shipmentHeader[0].invoicedate)));
                    $("#txtliability").val(shipmentHeader[0].brinksliablity);
                    $("#txtCustomValue").val(shipmentHeader[0].customvalue);
                    $("#txttransportexpenses").val(shipmentHeader[0].transport_expenses);
                    $("#txtdestdutytax").val(shipmentHeader[0].destination_duty_tax);
                    $("#txtInvoiceValue").val(shipmentHeader[0].invoicevalue);
                    $("#ddlservicetype").data('kendoDropDownList').value(shipmentHeader[0].servicetype_Guid);
                    // $('#ddlcarrier option[value=' + shipmentHeader[0].carrier_guid +']').attr('selected', 'selected');
                    $("#ddlcarrier").data('kendoDropDownList').value(shipmentHeader[0].carrier_guid);
                    $("#remarks").val(shipmentHeader[0].remarks);
                    $("#billofentry").val(shipmentHeader[0].billofentry);
                    $("#OtherExpense").val(shipmentHeader[0].userclearancefees);
                    // $("#CONODNotifications").val(shipmentHeader[0].ispackinglistrequired);
                    if (shipmentHeader[0].ispackinglistrequired) {
                        $("#CONODNotifications").prop("checked", true);
                    }
                    else {
                        $("#CONODNotifications").prop("checked", false);
                    }
                    //  $('input[name="CONODNotifications"]:checked').val(shipmentHeader[0].ispackinglistrequired);

                    //set data in HAWB details page
                    var shipmentType = $("input[name = 'Selectedshipmentype']:checked").attr("text");
                    var shipperName = $("#txtRequester").val();
                    var shipmentid = $("#shipmentid").val();
                    var MAWBNo = $("#txtmawabno").val();
                    var consigneeName = $("#txtconsignee_customer_id").val();
                    $("#HAWB_shipmentid").val(shipmentid);
                    $("#ShipmentType").text(shipmentType);
                    $("#MAWB").text(MAWBNo);
                    $("#shipperName").text(shipperName);
                    $("#ConsigneeName").text(consigneeName);

                    //bind HAWB details
                    var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                    //  Console.log(response.data.Table4);
                    var HAWBGriddata = JSON.parse(response[3]);
                    HAWBGrid.dataSource.data(HAWBGriddata);

                    //bind packinglist
                    var packingListGrid = $("#grdpackinglist").data("kendoGrid");
                    //  Console.log(response.data.Table4);
                    var data = JSON.parse(response[4]);
                    packingListGrid.dataSource.data(data);

                    $("#lblshipperName").text($("#txtRequester").val());
                    $("#lblconsigneeName").text($("#txtconsignee_customer_id").val());
                    $("#lblMAWB").text($("#txtmawabno").val());
                    //remove style from section
                    $('.s1').css('display', "none");
                    $("#shipHeader").css("display", "block");

                    $("#btnnext_shipment").css("display", "none");
                    $("#btHAWB_Next").css("display", "none");
                    $("#btnPackingList_Next").css("display", "none");
                    $(".RO-buttonsprevious .btn-previous").css("display", "none");
                    $(".btnCommonButton").css("display", "none");
                    $(".btnRoNext").remove();
                    var r = $('<button type="button" class="btn btn-next btnRoNext">Next</button>');
                    $(".RO-buttons").append(r);
                    var r = $('<button type="button" class="btn btn-previous btnRoPrevious">previous</button>');
                    $(".RO-buttonsprevious").append(r);
                    $("#myROShipmentModal").modal('show');
                },
                error: function (response) {
                    //alert("Contact To Admin");
                    swal({
                        title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                }

            });

        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            // alert("please select record");
        }
    });

    //$("#ROSHIPClose").click(function () {
    //    debugger
    //    $("#shipHeader").css("display", "none");
    //});
    //RO Next button click only process tracker not heat to db
    $(document).on('click', '.RO-buttons .btnRoNext', function () {
        // $('.btnRoNext').on('click', function () {
        debugger
        //next step
        // var parent_fieldset = $(this).parents('fieldset');
        var parent_fieldset = $(this).parents('.s1');
        var next_step = true;
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (next_step) {
            parent_fieldset.fadeOut(400, function () {
                // change icons
                current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                // progress bar
                bar_progress(progress_line, 'right');
                // show next step
                $(this).next().fadeIn();
                // scroll window to beginning of the form
                scroll_to_class($('.f1'), 20);
            });
        }
    });

    $(document).on('click', '.RO-buttonsprevious .btnRoPrevious', function () {
        debugger

        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        $(this).parents('.s1').fadeOut(400, function () {
            // change icons
            current_active_step.removeClass('active').prev().removeClass('activated').addClass('active');
            // progress bar
            bar_progress(progress_line, 'left');
            // show previous step
            $(this).prev().fadeIn();
            // scroll window to beginning of the form
            scroll_to_class($('.f1'), 20);
        });
    });
    //save header details{


    $("#btnROPackingList_Next").click(function () {
        debugger
        var statusid = $("#statusid").val();
        var ROpckGrid = $("#grdROpackinglist").data("kendoGrid");
        var entityGrid = $("#grdselectedROpackinglist").data("kendoGrid");
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.s3');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (ROpckGrid.dataSource.data().length == 0 && entityGrid.dataSource.data().length == 0) {
            if (next_step1) {

                parent_fieldset.fadeOut(400, function () {
                    debugger
                    // change icons
                    current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                    // progress bar
                    bar_progress(progress_line, 'right');
                    // show next step
                    $(this).next().fadeIn();
                    // scroll window to beginning of the form
                    scroll_to_class($('.f1'), 20);
                });
            }
            return false;
        }
        var stCount = 0;
        if (statusid == "15") {
            stCount++;
        }
        if (statusid == "16") {
            stCount++;
        }
        if (statusid == "17") {
            stCount++;
        }
        if (statusid == "47") {
            stCount++;
        }
        var PermissionEdit = '@ViewContext.Controller.HasPermission("EDIT").ToString()';

        if (stCount != 0 || PermissionEdit == 'False') {
            if (next_step1) {
                parent_fieldset.fadeOut(400, function () {
                    debugger
                    // change icons
                    current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                    // progress bar
                    bar_progress(progress_line, 'right');
                    // show next step
                    $(this).next().fadeIn();
                    // scroll window to beginning of the form
                    scroll_to_class($('.f1'), 20);
                });
            }
            return false;
        }
        debugger;
        var ROQty = parseInt($("#releaseqty").val());
        var ROWt = parseFloat($("#releaseweight").val());
        var pckQty = 0;
        var pckWt = 0;
        debugger;
        if (entityGrid.dataSource.data().length != 0) {
            var pckList = [];
            debugger;
            for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {
                pckWt = pckWt + entityGrid.dataSource.data()[i].weight;
                var details = {
                    ROPackingList_Guid: generateguid(),
                    ReleaseOrder_Guid: $("#releaseorder_Guid").val(),
                    packinglistid_Guid: entityGrid.dataSource.data()[i].packinglistid,
                    shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                    hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                    statusid: 28,
                    bar_type_Guid: entityGrid.dataSource.data()[i].bar_type_Guid
                }
                pckList.push(details);
            }
            debugger;
            if (ROWt != pckWt) {
                swal({
                    title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with RO Qty & Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            debugger;
            $.ajax({
                url: "./InsertReleaseOrderPackingList",
                type: "POST",
                data: { obj: pckList },
                dataType: "json",
                success: function (response) {
                    debugger
                    if (response == 0) {
                        debugger;
                        next_step1 = true;
                        if (next_step1) {

                            parent_fieldset.fadeOut(400, function () {
                                debugger
                                // change icons
                                current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                                // progress bar
                                bar_progress(progress_line, 'right');
                                // show next step
                                $(this).next().fadeIn();
                                // scroll window to beginning of the form
                                scroll_to_class($('.f1'), 20);
                            });
                        }

                    }
                    else {
                        swal({
                            title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                        return false;
                        next_step1 = false;
                    }

                },
                error: function (response) {
                    debugger;
                    //alert("Contact To Admin");
                    swal({
                        title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }

            });
        }
        else {
            next_step1 = true;
            if (next_step1) {

                parent_fieldset.fadeOut(400, function () {
                    debugger
                    // change icons
                    current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                    // progress bar
                    bar_progress(progress_line, 'right');
                    // show next step
                    $(this).next().fadeIn();
                    // scroll window to beginning of the form
                    scroll_to_class($('.f1'), 20);
                });
            }
        }

    });


    $('#btnRODocUpload').click(function () {

        debugger
        var fileUpload = $(".ROFile");

        if (fileUpload[0].files.length == 0) {
            swal({
                title: "<small style=\"color: #000000;\"> Please select release order document</small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
        }
        //var data= $(".ROFile")["0"].attr('docType');
        // var files = fileUpload.files;
        // Create FormData object    
        var formData = new FormData();
        var count = 0;
        var docData = [];
        // Looping over all files and add it to FormData object    
        for (var i = 0; i < fileUpload.length; i++) {
            if (fileUpload[i].files.length == 0) {
                count++;
            }
            formData.append("ReleaseOrder_Guid", $("#releaseorder_Guid").val());
            formData.append("document_type", $(".ROFile")["" + i + ""].attributes[2].nodeValue);
            formData.append("files", fileUpload[i].files[0]);
            formData.append("remarks", $("#txtDocRemarks").val());
        }
        if (count > 1) {
            swal({
                title: "<small style=\"color: #000000;\"> All * fields are mandatory</small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
        }
        $.ajax({
            url: './UploadROFiles',
            type: "POST",
            dataType: "json",
            //contentType: 'multipart/form-data',
            contentType: false, // Not to set any content header    
            processData: false, // Not to process data    
            data: formData,
            async: false,
            success: function (result) {
                debugger
                //bind document details
                var RODOCGrid = $("#RODocGrid").data("kendoGrid");
                //  Console.log(response.data.Table4);
                var RODocGriddata = JSON.parse(result);
                RODOCGrid.dataSource.data(RODocGriddata);
                //if (result != "") {
                //$('#FileBrowse').find("*").prop("disabled", true);
                LoadProgressBarFORRO();
                LoadProgressBarFORROMISC(); //calling LoadProgressBar function to load the progress bar.
                // }
            },
            error: function (err) {
                alert(err.statusText);
            }
        });
    });




    //Save as draft button code
    $('#btnROSaveAsDraft').click(function () {
        debugger
        var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        if (selectedItem != null) {
            var count = 0;
            if ($("#referenceno").val() == "") {
                document.getElementById("referenceno").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("referenceno").style.border = "1px solid #cccccc";
            }
            if ($("#releaseorderdate").val() == "") {
                document.getElementById("releaseorderdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseorderdate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseondate").val() == "") {
                document.getElementById("releaseondate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseondate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseqty").val() == "") {
                document.getElementById("releaseqty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseqty").style.border = "1px solid #cccccc";
            }
            if ($("#releaseweight").val() == "") {
                document.getElementById("releaseweight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseweight").style.border = "1px solid #cccccc";
            }

            if (count > 0) {
                //alert(count);
                // swal("Information!", "Please Fill All Required Field.");
                swal({
                    title: "<small style=\"color: #000000;\"> Please Fill All * Required Field. </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            var oldreleaseQty = $("#OldReleaseQty").val() != "" ? $("#OldReleaseQty").val() : 0;
            TotalQty = parseInt(oldreleaseQty) + parseInt(selectedItem.AvailableQty);
            if (TotalQty < $("#releaseqty").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            var oldreleaseWt = $("#OldReleaseWt").val() != "" ? $("#OldReleaseWt").val() : 0;
            var TotalWt = parseFloat(oldreleaseWt) + parseFloat(selectedItem.AvailableQty);
            if (TotalWt < $("#releaseweight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var hddetails = {
                shipmentid_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                mawbno: selectedItem.mawbno,
                referenceno: $("#referenceno").val(),
                selectedreleaseorderdate: $("#releaseorderdate").val(),
                selectedreleaseondate: $("#releaseondate").val(),
                releaseqty: $("#releaseqty").val(),
                releaseweight: $("#releaseweight").val(),
                ROremarks: ($("#ROremarks").val() != null ? $("#ROremarks").val() : ""),
                releaseorder_Guid: $("#releaseorder_Guid").val(),
                statusid: 13,
                isCreatedInternally: false,
                isapproved: false
            }
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one shipment </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

        //packinglist
        var pckentityGrid = $("#grdselectedROpackinglist").data("kendoGrid");
        if (pckentityGrid.dataSource.data().length != 0) {
            var pckList = [];
            for (var i = 0; i <= pckentityGrid.dataSource.data().length - 1; i++) {

                var pckdetails = {
                    ROPackingList_Guid: generateguid(),
                    ReleaseOrder_Guid: $("#releaseorder_Guid").val(),
                    packinglistid_Guid: pckentityGrid.dataSource.data()[i].packinglistid,
                    shipmentid_Guid: pckentityGrid.dataSource.data()[i].shipmentid_Guid,
                    hawbid_Guid: pckentityGrid.dataSource.data()[i].hawbid_Guid,
                    statusid: 28,
                    bar_type_Guid: pckentityGrid.dataSource.data()[i].bar_type_Guid
                }
                pckList.push(pckdetails);
            }
        }
        var AallData = {
            header: hddetails,
            pckList: pckList
        }
        $.ajax({
            url: "./saveReleaseOrderCommonData",
            type: "POST",
            data: { obj: AallData },
            dataType: "json",
            success: function (response) {
                debugger
                //alert("success");
                if (response.ReturnValue == "0") {
                    $("#releaseorder_Guid").val(response.ROID);
                    $("#btnROSubmit").show();
                    $("#btnROSaveAndApproved").show();
                    $("#statusid").val('13');
                    swal({
                        title: "<small style=\"color: #000000;\">Data Save Successfully </small>",
                        customClass: 'swal-wide',
                        html: true

                    });

                    $("#OldReleaseQty").val($("#releaseqty").val());
                    $("#OldReleaseWt").val($("#releaseweight").val());
                    $.ajax({
                        url: "./selectedShipmentOfRO",
                        type: "POST",
                        data: { shipmentId: selectedItem.shipmentid_Guid },
                        dataType: "json",
                        success: function (response2) {
                            debugger;
                            //bind packinglist
                            var shipmentGrid = $("#ROShipmentGrid").data("kendoGrid");
                            shipmentGrid.dataSource.filter([]);
                            shipmentGrid.dataSource.data([]);
                            shipmentGrid.dataSource.data(response2.Data);
                            shipmentGrid.select($("tr:first", shipmentGrid.tbody));
                        },
                        error: function (response) {
                            //alert("Contact To Admin");
                            swal({
                                title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                customClass: 'swal-wide',
                                html: true

                            });
                            return false;
                        }

                    });
                }
                else if (response.ReturnValue == "-2") {
                    swal({
                        title: "<small style=\"color: #000000;\">Weight Not Available</small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
                else {
                    swal({
                        title: "<small style=\"color: #000000;\">Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
            },
            error: function (response) {
                debugger
                //alert("Contact To Admin");
                swal({
                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
                next_step1 = false;
            }
        });
    });
    //Save and approved button code
    $('#btnROSaveAndApproved').click(function () {

        var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        if (selectedItem != null) {
            var count = 0;
            if ($("#referenceno").val() == "") {
                document.getElementById("referenceno").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("referenceno").style.border = "1px solid #cccccc";
            }
            if ($("#releaseorderdate").val() == "") {
                document.getElementById("releaseorderdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseorderdate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseondate").val() == "") {
                document.getElementById("releaseondate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseondate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseqty").val() == "") {
                document.getElementById("releaseqty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseqty").style.border = "1px solid #cccccc";
            }
            if ($("#releaseweight").val() == "") {
                document.getElementById("releaseweight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseweight").style.border = "1px solid #cccccc";
            }

            if (count > 0) {
                //alert(count);
                // swal("Information!", "Please Fill All Required Field.");
                swal({
                    title: "<small style=\"color: #000000;\"> Please Fill All * Required Field. </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var oldreleaseQty = $("#OldReleaseQty").val() != "" ? $("#OldReleaseQty").val() : 0;
            TotalQty = parseInt(oldreleaseQty) + parseInt(selectedItem.AvailableQty);
            if (TotalQty < $("#releaseqty").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            var oldreleaseWt = $("#OldReleaseWt").val() != "" ? $("#OldReleaseWt").val() : 0;
            var TotalWt = parseFloat(oldreleaseWt) + parseFloat(selectedItem.AvailableQty);
            if (TotalWt < $("#releaseweight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var hddetails = {
                shipmentid_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                mawbno: selectedItem.mawbno,
                referenceno: $("#referenceno").val(),
                selectedreleaseorderdate: $("#releaseorderdate").val(),
                selectedreleaseondate: $("#releaseondate").val(),
                releaseqty: $("#releaseqty").val(),
                releaseweight: $("#releaseweight").val(),
                ROremarks: ($("#ROremarks").val() != null ? $("#ROremarks").val() : ""),
                releaseorder_Guid: $("#releaseorder_Guid").val(),
                statusid: 15,
                isCreatedInternally: false,
                isapproved: true
            }
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one shipment </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

        //packinglist
        var pckentityGrid = $("#grdselectedROpackinglist").data("kendoGrid");
        if (pckentityGrid.dataSource.data().length != 0) {
            var pckList = [];
            for (var i = 0; i <= pckentityGrid.dataSource.data().length - 1; i++) {

                var pckdetails = {
                    ROPackingList_Guid: generateguid(),
                    ReleaseOrder_Guid: $("#releaseorder_Guid").val(),
                    packinglistid_Guid: pckentityGrid.dataSource.data()[i].packinglistid,
                    shipmentid_Guid: pckentityGrid.dataSource.data()[i].shipmentid_Guid,
                    hawbid_Guid: pckentityGrid.dataSource.data()[i].hawbid_Guid,
                    statusid: 28,
                    bar_type_Guid: pckentityGrid.dataSource.data()[i].bar_type_Guid
                }
                pckList.push(pckdetails);
            }
        }
        //Document Upload
        var fileUpload = $(".ROFile");

        //var formData = new FormData();

        //var docData = [];
        //// Looping over all files and add it to FormData object    
        //for (var i = 0; i < fileUpload.length; i++) {

        //    formData.append("ReleaseOrder_Guid", $("#releaseorder_Guid").val());
        //    formData.append("document_type", $(".ROFile")["" + i + ""].attributes[2].nodeValue);
        //    formData.append("files", fileUpload[i].files[0]);
        //    formData.append("remarks", $("#txtDocRemarks").val());
        //}

        //Save Data
        var AallData = {
            header: hddetails,
            pckList: pckList
        }
        $.ajax({
            url: "./saveReleaseOrderCommonData",
            type: "POST",
            data: { obj: AallData },
            dataType: "json",
            success: function (response) {
                debugger
                if (response.ReturnValue == "0") {
                    $("#releaseorder_Guid").val(response.ROID);
                    $("#btnROSaveAsDraft").hide();
                    $("#btnROSubmit").hide();
                    $("#btnROSaveAndApproved").show();
                    $("#btnROApproved").show();
                    $("#btnrejectRO").hide();
                    $("#statusid").val('15');
                    swal({
                        title: "<small style=\"color: #000000;\">Data Save and Approved Successfully </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    $("#OldReleaseQty").val($("#releaseqty").val());
                    $("#OldReleaseWt").val($("#releaseweight").val());
                    $.ajax({
                        url: "./selectedShipmentOfRO",
                        type: "POST",
                        data: { shipmentId: selectedItem.shipmentid_Guid },
                        dataType: "json",
                        success: function (response2) {
                            debugger;
                            //bind packinglist
                            var shipmentGrid = $("#ROShipmentGrid").data("kendoGrid");
                            shipmentGrid.dataSource.filter([]);
                            shipmentGrid.dataSource.data([]);
                            shipmentGrid.dataSource.data(response2.Data);
                            shipmentGrid.select($("tr:first", shipmentGrid.tbody));
                        },
                        error: function (response) {
                            //alert("Contact To Admin");
                            swal({
                                title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                customClass: 'swal-wide',
                                html: true

                            });
                            return false;
                        }

                    });
                }
                else if (response.ReturnValue == "-2") {
                    swal({
                        title: "<small style=\"color: #000000;\">Weight Not Available</small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
                else {
                    swal({
                        title: "<small style=\"color: #000000;\">Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
            },
            error: function (response) {
                //alert("Contact To Admin");
                swal({
                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
                next_step1 = false;
            }
        });
    });
    //Requested button code
    $('#btnROSubmit').click(function () {

        var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        if (selectedItem != null) {
            var count = 0;
            if ($("#referenceno").val() == "") {
                document.getElementById("referenceno").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("referenceno").style.border = "1px solid #cccccc";
            }
            if ($("#releaseorderdate").val() == "") {
                document.getElementById("releaseorderdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseorderdate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseondate").val() == "") {
                document.getElementById("releaseondate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseondate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseqty").val() == "") {
                document.getElementById("releaseqty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseqty").style.border = "1px solid #cccccc";
            }
            if ($("#releaseweight").val() == "") {
                document.getElementById("releaseweight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseweight").style.border = "1px solid #cccccc";
            }

            if (count > 0) {
                //alert(count);
                // swal("Information!", "Please Fill All Required Field.");
                swal({
                    title: "<small style=\"color: #000000;\"> Please Fill All * Required Field. </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var oldreleaseQty = $("#OldReleaseQty").val() != "" ? $("#OldReleaseQty").val() : 0;
            TotalQty = parseInt(oldreleaseQty) + parseInt(selectedItem.AvailableQty);
            if (TotalQty < $("#releaseqty").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            var oldreleaseWt = $("#OldReleaseWt").val() != "" ? $("#OldReleaseWt").val() : 0;
            var TotalWt = parseFloat(oldreleaseWt) + parseFloat(selectedItem.AvailableQty);
            if (TotalWt < $("#releaseweight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var hddetails = {
                shipmentid_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                mawbno: selectedItem.mawbno,
                referenceno: $("#referenceno").val(),
                selectedreleaseorderdate: $("#releaseorderdate").val(),
                selectedreleaseondate: $("#releaseondate").val(),
                releaseqty: $("#releaseqty").val(),
                releaseweight: $("#releaseweight").val(),
                ROremarks: ($("#ROremarks").val() != null ? $("#ROremarks").val() : ""),
                releaseorder_Guid: $("#releaseorder_Guid").val(),
                statusid: 14,
                isCreatedInternally: false,
                isapproved: false
            }
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one shipment </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

        //packinglist
        var pckentityGrid = $("#grdselectedROpackinglist").data("kendoGrid");
        if (pckentityGrid.dataSource.data().length != 0) {
            var pckList = [];
            for (var i = 0; i <= pckentityGrid.dataSource.data().length - 1; i++) {

                var pckdetails = {
                    ROPackingList_Guid: generateguid(),
                    ReleaseOrder_Guid: $("#releaseorder_Guid").val(),
                    packinglistid_Guid: pckentityGrid.dataSource.data()[i].packinglistid,
                    shipmentid_Guid: pckentityGrid.dataSource.data()[i].shipmentid_Guid,
                    hawbid_Guid: pckentityGrid.dataSource.data()[i].hawbid_Guid,
                    statusid: 28,
                    bar_type_Guid: pckentityGrid.dataSource.data()[i].bar_type_Guid
                }
                pckList.push(pckdetails);
            }
        }
        //Document Upload
        //var fileUpload = $(".ROFile"); 
        //var formData = new FormData();

        //var docData = [];
        //// Looping over all files and add it to FormData object    
        //for (var i = 0; i < fileUpload.length; i++) {

        //    formData.append("ReleaseOrder_Guid", $("#releaseorder_Guid").val());
        //    formData.append("document_type", $(".ROFile")["" + i + ""].attributes[2].nodeValue);
        //    formData.append("files", fileUpload[i].files[0]);
        //    formData.append("remarks", $("#txtDocRemarks").val());
        //}

        //Save Data
        var AallData = {
            header: hddetails,
            pckList: pckList
        }
        $.ajax({
            url: "./saveReleaseOrderCommonData",
            type: "POST",
            data: { obj: AallData },
            dataType: "json",
            success: function (response) {
                debugger
                if (response.ReturnValue == "0") {
                    $("#releaseorder_Guid").val(response.ROID);
                    $("#btnROSaveAsDraft").hide();
                    $("#btnROSubmit").hide();
                    $("#btnrejectRO").show();
                    $("#btnROSaveAndApproved").show();
                    $("#btnROApproved").show();
                    $("#statusid").val('14');
                    swal({
                        title: "<small style=\"color: #000000;\">Data Save Successfully </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    $("#OldReleaseQty").val($("#releaseqty").val());
                    $("#OldReleaseWt").val($("#releaseweight").val());
                    $.ajax({
                        url: "./selectedShipmentOfRO",
                        type: "POST",
                        data: { shipmentId: selectedItem.shipmentid_Guid },
                        dataType: "json",
                        success: function (response2) {
                            debugger;
                            //bind packinglist
                            var shipmentGrid = $("#ROShipmentGrid").data("kendoGrid");
                            shipmentGrid.dataSource.filter([]);
                            shipmentGrid.dataSource.data([]);
                            shipmentGrid.dataSource.data(response2.Data);
                            shipmentGrid.select($("tr:first", shipmentGrid.tbody));
                        },
                        error: function (response) {
                            //alert("Contact To Admin");
                            swal({
                                title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                customClass: 'swal-wide',
                                html: true

                            });
                        }

                    });
                }
                else if (response.ReturnValue == "-2") {
                    swal({
                        title: "<small style=\"color: #000000;\">Weight Not Available</small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
                else {
                    swal({
                        title: "<small style=\"color: #000000;\">Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
            },
            error: function (response) {
                //alert("Contact To Admin");
                swal({
                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
                next_step1 = false;
            }
        });
    });
    //Approved button code
    $('#btnROApproved').click(function () {

        var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        if (selectedItem != null) {
            var count = 0;
            if ($("#referenceno").val() == "") {
                document.getElementById("referenceno").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("referenceno").style.border = "1px solid #cccccc";
            }
            if ($("#releaseorderdate").val() == "") {
                document.getElementById("releaseorderdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseorderdate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseondate").val() == "") {
                document.getElementById("releaseondate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseondate").style.border = "1px solid #cccccc";
            }
            if ($("#releaseqty").val() == "") {
                document.getElementById("releaseqty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseqty").style.border = "1px solid #cccccc";
            }
            if ($("#releaseweight").val() == "") {
                document.getElementById("releaseweight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("releaseweight").style.border = "1px solid #cccccc";
            }

            if (count > 0) {
                //alert(count);
                // swal("Information!", "Please Fill All Required Field.");
                swal({
                    title: "<small style=\"color: #000000;\"> Please Fill All * Required Field. </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var oldreleaseQty = $("#OldReleaseQty").val() != "" ? $("#OldReleaseQty").val() : 0;
            TotalQty = parseInt(oldreleaseQty) + parseInt(selectedItem.AvailableQty);
            if (TotalQty < $("#releaseqty").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            var oldreleaseWt = $("#OldReleaseWt").val() != "" ? $("#OldReleaseWt").val() : 0;
            var TotalWt = parseFloat(oldreleaseWt) + parseFloat(selectedItem.AvailableQty);
            if (TotalWt < $("#releaseweight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Release Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var hddetails = {
                shipmentid_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                mawbno: selectedItem.mawbno,
                referenceno: $("#referenceno").val(),
                selectedreleaseorderdate: $("#releaseorderdate").val(),
                selectedreleaseondate: $("#releaseondate").val(),
                releaseqty: $("#releaseqty").val(),
                releaseweight: $("#releaseweight").val(),
                ROremarks: ($("#ROremarks").val() != null ? $("#ROremarks").val() : ""),
                releaseorder_Guid: $("#releaseorder_Guid").val(),
                statusid: 15,
                isCreatedInternally: false,
                isapproved: true
            }
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one shipment </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

        //packinglist
        var pckentityGrid = $("#grdselectedROpackinglist").data("kendoGrid");
        if (pckentityGrid.dataSource.data().length != 0) {
            var pckList = [];
            for (var i = 0; i <= pckentityGrid.dataSource.data().length - 1; i++) {

                var pckdetails = {
                    ROPackingList_Guid: generateguid(),
                    ReleaseOrder_Guid: $("#releaseorder_Guid").val(),
                    packinglistid_Guid: pckentityGrid.dataSource.data()[i].packinglistid,
                    shipmentid_Guid: pckentityGrid.dataSource.data()[i].shipmentid_Guid,
                    hawbid_Guid: pckentityGrid.dataSource.data()[i].hawbid_Guid,
                    statusid: 28,
                    bar_type_Guid: pckentityGrid.dataSource.data()[i].bar_type_Guid
                }
                pckList.push(pckdetails);
            }
        }
        //Document Upload
        //var fileUpload = $(".ROFile"); 
        //var formData = new FormData();

        //var docData = [];
        //// Looping over all files and add it to FormData object    
        //for (var i = 0; i < fileUpload.length; i++) {

        //    formData.append("ReleaseOrder_Guid", $("#releaseorder_Guid").val());
        //    formData.append("document_type", $(".ROFile")["" + i + ""].attributes[2].nodeValue);
        //    formData.append("files", fileUpload[i].files[0]);
        //    formData.append("remarks", $("#txtDocRemarks").val());
        //}

        //Save Data
        var AallData = {
            header: hddetails,
            pckList: pckList
        }
        $.ajax({
            url: "./saveReleaseOrderCommonData",
            type: "POST",
            data: { obj: AallData },
            dataType: "json",
            success: function (response) {
                debugger
                if (response.ReturnValue == "0") {
                    $("#releaseorder_Guid").val(response.ROID);
                    $("#btnROSaveAsDraft").hide();
                    $("#btnROSubmit").hide();
                    $("#btnROSaveAndApproved").hide();
                    $("#btnROApproved").hide();
                    // $("#btnContDO").show();
                    $("#statusid").val('15');
                    swal({
                        title: "<small style=\"color: #000000;\">Data Approved Successfully </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    $("#OldReleaseQty").val($("#releaseqty").val());
                    $("#OldReleaseWt").val($("#releaseweight").val());
                    $.ajax({
                        url: "./selectedShipmentOfRO",
                        type: "POST",
                        data: { shipmentId: selectedItem.shipmentid_Guid },
                        dataType: "json",
                        success: function (response2) {
                            debugger;
                            //bind packinglist
                            var shipmentGrid = $("#ROShipmentGrid").data("kendoGrid");
                            shipmentGrid.dataSource.filter([]);
                            shipmentGrid.dataSource.data([]);
                            shipmentGrid.dataSource.data(response2.Data);
                            shipmentGrid.select($("tr:first", shipmentGrid.tbody));
                        },
                        error: function (response) {
                            //alert("Contact To Admin");
                            swal({
                                title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                customClass: 'swal-wide',
                                html: true

                            });
                        }

                    });
                }
                else if (response.ReturnValue == "-2") {
                    swal({
                        title: "<small style=\"color: #000000;\">Weight Not Available</small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
                else {
                    swal({
                        title: "<small style=\"color: #000000;\">Contact To Admin </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                    next_step1 = false;
                }
            },
            error: function (response) {
                //alert("Contact To Admin");
                swal({
                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                next_step1 = false;
            }
        });
    });

    ////Rejection Code
    //$('#btnreject').click(function () {

    //});
});

function LoadProgressBarFORROMISC() {
    var progressbar = $("#progressbar-ROMISC");
    var progressLabel = $(".progress-ROMISClabel");
    progressbar.show();
    $("#progressbar-ROMISC").progressbar({
        //value: false,  
        change: function () {
            progressLabel.text(
                progressbar.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel.text("Loading Completed!");
            progressbar.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel.text("");
            $("#lblROMISC").text("Upload Sucessfully");
            progressbar.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar.progressbar("value") || 0;
        progressbar.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}

function LoadProgressBarFORRO() {
    var progressbar = $("#progressbar-RO");
    var progressLabel = $(".progress-ROlabel");
    progressbar.show();
    $("#progressbar-RO").progressbar({
        //value: false,  
        change: function () {
            progressLabel.text(
                progressbar.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel.text("Loading Completed!");
            progressbar.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel.text("");
            $("#lblRO").text("Upload Sucessfully");
            progressbar.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar.progressbar("value") || 0;
        progressbar.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}



function ROMove() {
    debugger;
    var grid1 = $("#grdROpackinglist").data("kendoGrid");
    var grid2 = $("#grdselectedROpackinglist").data("kendoGrid");
    debugger;

    var S_item = grid1.dataItem(grid1.select());
    var rows = grid1.select();
    var total = parseFloat($(".ROTotalweight").text()) || 0;
    var hidright = parseFloat($("#hdnrightwt").val()) || 0;;

    debugger;
    var tcode = S_item.Code;
    if (rows.length != 0) {
        rows.each(function (index, row) {
            var selectedRow = grid1.dataItem(row);
            //-move to grid2
            //var ins = { SrNo: selectedRow.SrNo, BarId: selectedRow.BarId, Weight: selectedRow.Weight }; //id=1,rating=9.2,year=1995,title="The Godfather"
            grid2.dataSource.insert(selectedRow);
            //total += Number(parseFloat(selectedRow.weight));
            //$("#hdnrightwt").val(total);

        });
        debugger


        var count = grid2.dataSource.total();

        rows.each(function () {

            grid1.removeRow($(this).closest('tr'));

        });
        var count1 = grid1.select();

        var ligrid = $("#grdselectedROpackinglist").data("kendoGrid");
        var lidata = ligrid.dataSource.data();
        var Weight = 0;
        $.each(lidata, function (i, row) {
            Weight = parseFloat(parseFloat(Weight) + parseFloat(row.weight)).toFixed(4);
        });
        if (count1.length == 0) {
            $("#ROSelectwt").text(" ");
            $(".ROTotalQty").text(0);
            $("#hdnwt").val(0);
        }
        debugger;
        // $(".ROTotalQty").text(grid2.dataSource.data().length);
        $("#hdnrightwt").val(Weight);
        $(".ROTotalweight").text(count + " Bar  " + Weight + "  " + tcode);
    }
    else {
        $("#ROSelectwt").text(" ");
        $(".ROTotalQty").text(0);
        $("#hdnwt").val(0);
        swal({
            title: "<small style=\"color: #000000;\">please select Bar No</small>",
            customClass: 'swal-wide',
            html: true

        });
    }
}

function ROReverse() {
    debugger
    var grid2 = $("#grdselectedROpackinglist").data("kendoGrid");
    var S_item = grid2.dataItem(grid2.select());
    var rows = grid2.select();
    var tcode = S_item.Code;
    //var total = Number(parseFloat($(".ROTotalweight").text()));
    var total = Number(parseFloat($("#hdnrightwt").val()));
    if (rows != null) {
        rows.each(function (index, row) {
            var selectedRow = grid2.dataItem(row);
            //-move to grid2
            var grid1 = $("#grdROpackinglist").data("kendoGrid");
            grid1.dataSource.insert(selectedRow);

        });

        rows.each(function () {
            grid2.removeRow($(this).closest('tr'));
        });
        var ligrid = $("#grdselectedROpackinglist").data("kendoGrid");
        var lidata = ligrid.dataSource.data();
        var Weight = 0;
        $.each(lidata, function (i, row) {
            Weight = parseFloat(parseFloat(Weight) + parseFloat(row.weight)).toFixed(4);
        });
        var count = grid2.dataSource.total();
        $("#hdnrightwt").val(Weight);
        //$(".ROTotalQty").text(grid2.dataSource.data().length);

        $(".ROTotalweight").text(count + " Bar  " + Weight + "  " + tcode);
    }
    else {
        swal({
            title: "<small style=\"color: #000000;\">please select Bar No</small>",
            customClass: 'swal-wide',
            html: true

        });
    }
}

function IsDigit(evt, elementId) {
    var charCode = evt.charCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode != 46 && charCode != 0) {
        return false;
    }
    else {
        var len = document.getElementById(elementId).value.length;
        var index = document.getElementById(elementId).value.indexOf('.');
        if (charCode == 0) {
            return true;
        }
        if (index > 0 && charCode == 46) {
            return false;
        }
        if (index > 0) {
            var CharAfterdot = (len + 1) - index;
            if (CharAfterdot > 5) {
                return false;
            }
        }
    }
    return true;
}
function RO_PackingGrid_Bagtype() {
    debugger;
    var bar_type_Guid = $("#ddlbagtype").val();
    var entityGrid = $("#ROShipmentGrid").data("kendoGrid");
    var sItem = entityGrid.dataItem(entityGrid.select());
    var shipmentid_Guid = sItem.shipmentid_Guid;
    var hawbid_Guid = sItem.hawbid_Guid;


    debugger;
    $.ajax({
        url: './GetRO_PackingGrid_Bagtype',
        type: "POST",
        data: { bar_type_Guid: bar_type_Guid, shipmentid_Guid: shipmentid_Guid, hawbid_Guid: hawbid_Guid },
        dataType: "json",
        success: function (response6) {
            debugger;
            var bagtype = [];
            var data = response6;
            for (var i = 0; i < data.length; i++) {

                bagtype.push(data);
            }
            debugger;
            var packingListGrid = $("#grdROpackinglist").data("kendoGrid");
            // var Robagid = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
            packingListGrid.dataSource.data(bagtype);
            debugger;
        },
        error: function (response) {
            debugger;
            swal({
                title: "<small style=\"color: #000000;\"> Error. </small>",
                customClass: 'swal-wide',
                html: true
            });
            debugger;
        }
    });
}
function RejectRealeseOrder() {
    var checkSession = funCheckSession();
    if (checkSession == 'false') {
        debugger;
        var entityGrid = $("#ReleaseOrderGrid").data("kendoGrid");
        var RejectItem = entityGrid.dataItem(entityGrid.select());
        var RejectionId = $("#ddlreason").val();
        var Reject_Remarks = $("#txt_reasionremarks").val();
        var count = 0;
        if ($("#ddlreason").val() == "") {
            document.getElementById("ddlreason").style.border = "1px solid red";
            count = count + 1;
        }
        else {
            document.getElementById("ddlreason").style.border = "1px solid #cccccc";
        }
        if ($("#txt_reasionremarks").val() == "") {
            document.getElementById("txt_reasionremarks").style.border = "1px solid red";
            count = count + 1;
        }
        else {
            document.getElementById("txt_reasionremarks").style.border = "1px solid #cccccc";
        }
        debugger;
        if (count > 0) {
            //alert(count);
            // swal("Information!", "Please Fill All Required Field.");
            swal({
                title: "<small style=\"color: #000000;\"> Please Fill All * Required Field. </small>",
                customClass: 'swal-wide',
                html: true

            });

            return false;

        }
        debugger;
        if (RejectItem != null) {
            swal({
                title: "<small style=\"color: #000000;\"> Are you sure? </small>",
                text: "Your will not be able to recover this row!",
                //type: "warning",
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: "Yes, Reject it!",
                closeOnConfirm: false,
                customClass: 'swal-wide',
                html: true
            },

                function (isConfirm) {
                    if (isConfirm) {
                        $.ajax({
                            url: "./RORejected",
                            type: "POST",
                            data: { RO_id: RejectItem.RO_Guid, RejectionId, Reject_Remarks },
                            dataType: "json",
                            success: function (response) {
                                debugger;
                                $("#btnrejectRO").hide();
                                $("#btnROSaveAsDraft").hide();
                                $("#btnROSubmit").hide();
                                $("#btnROSaveAndApproved").hide();
                                $("#btnROApproved").hide();

                                swal({
                                    title: "<small style=\"color: #000000;\">" + response + "</small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                                entityGrid.dataSource.read();
                                $("#myRORejectmodel").remove();
                                showPageLoadingSpinner();
                                location.reload();
                                //  $("#ddlreason")[0].selectedIndex = 0;
                                $("#txt_reasionremarks").val(' ');
                            },
                            error: function (response) {
                                // alert("Contact To Admin");
                                // swal("Contact To Admin");
                                swal({
                                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                            },
                        })
                    }
                });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> Please select any one row </small>",
                customClass: 'swal-wide',
                html: true

            });
        }
    }
}
function cancelReleaseOrder() {

    debugger; var checkSession = funCheckSession();
    if (checkSession == 'false') {
        var entityGrid = $("#ReleaseOrderGrid").data("kendoGrid");
        var cancelItem = entityGrid.dataItem(entityGrid.select());
        debugger;
        if (cancelItem != null) {
            swal({
                title: "<small style=\"color: #000000;\"> Are you sure? </small>",
                text: "Your will not be able to recover this row!",
                //type: "warning",
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: "Yes, delete it!",
                closeOnConfirm: false,
                customClass: 'swal-wide',
                html: true
            },

                function (isConfirm) {
                    if (isConfirm) {
                        $.ajax({
                            url: "./ROCancel",
                            type: "POST",
                            data: { RO_id: cancelItem.RO_Guid },
                            dataType: "json",
                            success: function (response) {
                                debugger;
                                swal({
                                    title: "<small style=\"color: #000000;\">" + response + "</small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                                entityGrid.dataSource.read();
                            },
                            error: function (response) {
                                // alert("Contact To Admin");
                                // swal("Contact To Admin");
                                swal({
                                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                            },
                        })
                    }
                });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> Please select any one row </small>",
                customClass: 'swal-wide',
                html: true

            });
        }
    }

}

function approvedReleaseOrder() {
    var checkSession = funCheckSession();
    if (checkSession == 'false') {
        debugger;
        var entityGrid = $("#ReleaseOrderGrid").data("kendoGrid");
        var approvedItem = entityGrid.dataItem(entityGrid.select());
        debugger;
        if (approvedItem != null) {

            swal({
                title: "<small style=\"color: #000000;\"> Are you sure want to approved? </small>",
                // text: "Your will not be able to recover this imaginary file!",
                // type: "warning",
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: "Yes!",
                closeOnConfirm: false,
                customClass: 'swal-wide',
                html: true
            },

                function (isConfirm) {
                    if (isConfirm) {

                        $.ajax({
                            url: "./ROapproved",
                            type: "POST",
                            data: { RO_id: approvedItem.RO_Guid },
                            dataType: "json",
                            success: function (response) {
                                debugger;
                                swal({
                                    title: "<small style=\"color: #000000;\">" + response + "</small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                                entityGrid.dataSource.read();
                            },
                            error: function (response) {
                                // alert("Contact To Admin");
                                //swal("Contact To Admin");
                                swal({
                                    title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                                    customClass: 'swal-wide',
                                    html: true

                                });
                            },
                        });
                    }
                });
        }
        else {
            //alert("Please select any row");
            swal({
                title: "<small style=\"color: #000000;\"> Please select any one row </small>",
                customClass: 'swal-wide',
                html: true

            });
        }

    }
}





