$(document).ready(function () {
    $(".btnVaultClose").click(function () {
        showPageLoadingSpinner();
        location.reload();
    });
    $("#btnVaultOpenDetails").click(function () {
        debugger;
        var entityGrid = $("#Vaultgrid").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        // var id = 'A8733DEB-C419-4F32-B5C1-B31A3D912978';
        if (selectedItem != null) {
            $.ajax({
                url: "./getVaultTransferDetails",
                type: "POST",
                data: { shipmentID: selectedItem.shipmentid },
                dataType: "json",
                success: function (response) {
                    debugger;
                    //bind Shipment details
                    var shipmentHeader = $("#grdopenvault").data("kendoGrid");
                    //  Console.log(response.data.Table4);
                    var shipmentdata = JSON.parse(response[0]);
                    shipmentHeader.dataSource.data(shipmentdata);
                    shipmentHeader.select($("tr:first", shipmentHeader.tbody));

                    //bind vault Transfer Data
                    var VaultDetails = JSON.parse(response[1]);

                    $("#vaulttransfer_Guid").val(VaultDetails[0].shipmentid);
                    $("#ddlTransferFromVault").data('kendoDropDownList').value(VaultDetails[0].Transfer_From_Vault_Guid);
                    $("#ddlTransferToVault").data('kendoDropDownList').value(VaultDetails[0].Transfer_To_Vault_Guid);
                    $("#ddlcarrier").data('kendoDropDownList').value(VaultDetails[0].carrierid);
                    $("#ddlVehicleNo").data('kendoDropDownList').value(VaultDetails[0].vehicleid);
                    $("#transfer_qty").val(VaultDetails[0].TransferQty);
                    $("#transfer_weight").val(VaultDetails[0].TransferWeight);
                    $("#transferdate").val(convertISTDate(new Date(VaultDetails[0].TransferDate)));
                    $("#remarks").val(VaultDetails[0].remarks);

                    //bind not selected packinglist
                    var packingListGrid = $("#grdVaultpackinglist").data("kendoGrid");
                    //  Console.log(response.data.Table4);
                    var data = JSON.parse(response[2]);
                    packingListGrid.dataSource.data(data);


                    //bind selected packinglist
                    var selectedpackingListGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
                    //  Console.log(response.data.Table4);
                    var selecteddata = JSON.parse(response[3]);
                    selectedpackingListGrid.dataSource.data(selecteddata);


                    //bind  document shipment
                    var shipdocumentgrid = $("#grd_Vaultdocument").data("kendoGrid")
                    var Vaultdocs = JSON.parse(response[4])
                    shipdocumentgrid.dataSource.data(Vaultdocs);

                    debugger;
                    $("#statusid").val(VaultDetails[0].statusid);
                    var chkstatus = VaultDetails[0].statusid;
                    if (chkstatus == "36") {
                        $("#btnvaultsavedraft").show();//save as draft
                        $("#btnvaultsubmitreq").show();//Submit

                        $("#btnvaultsubmitapproved").hide();//approved
                        $("#btnvaultapproved").hide();//save and approved
                    }
                    if (chkstatus == "37") {
                        $("#btnvaultsavedraft").hide();
                        $("#btnvaultsubmitreq").hide();//Submit

                        $("#btnvaultsubmitapproved").show();//approved
                        $("#btnvaultapproved").show();//save and approved
                    }
                    if (chkstatus == "38") {
                        $("#btnvaultsavedraft").hide();//save as draft
                        $("#btnvaultsubmitreq").hide();//Submit

                        $("#btnvaultsubmitapproved").hide();//approved
                        $("#btnvaultapproved").hide();//save and approved
                    }

                    $("#myNewRequestModal").modal('show');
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
    $("#btnVaultTransferChallan_Next").click(function () {
        //next step
        // var parent_fieldset = $(this).parents('fieldset');
        var parent_fieldset = $(this).parents('.v2');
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
    $("#btnVaultTransferfile").click(function () {
        debugger;

        // $("#txtmawabno").attr.css("border-color", "red");

        $(".vaultfile").each(function () {
            var files = $(this).val();

            if (files == '') {
                swal({
                    title: "<small style=\"color: #000000;\"> Please Upload All Files. </small>",
                    customClass: 'swal-wide',
                    html: true
                });
                return false;
            }
        });


        var shipmentid = $("#vaulttransfer_Guid").val();


        var fileData = new FormData();
        var fileUpload_Indivisual = $(".vaultfile");
        var lstDocs = [];
        for (var i = 0; i < fileUpload_Indivisual.length; i++) {
            var docs = {
                lblDocType: $(".lblDocType_" + i).text()
            };
            // docs.push($(".lblDocType_" + i).text());
            lstDocs.push(docs);
            fileData.append("document_type", $(".lblDocType_" + i).text());
            fileData.append(fileUpload_Indivisual[i].files[0].name, fileUpload_Indivisual[i].files[0]);
            fileData.append("shipmentid_Guid", $("#vaulttransfer_Guid").val());
            fileData.append("remarks", $("#txtVaultRemarks").val());
        }
        debugger
        fileData.append("docTypes", JSON.stringify(lstDocs));
        $.ajax({
            url: "./InsertVaultDocument",
            type: "POST",
            contentType: false, // Not to set any content header
            processData: false, // Not to process data
            data: fileData,
            async: false,
            success: function (response) {
                debugger;
                var grdfile = $("#grd_Vaultdocument").data("kendoGrid")
                // var shipdocumentgrid = $("#grd_shipdocument").data("kendoGrid")
                //var Shipmentdocs = JSON.parse(response[5])
                //shipdocumentgrid.dataSource.data(Shipmentdocs);

                var fileheader = JSON.parse(response);

                grdfile.dataSource.data(fileheader);

                swal({
                    title: "<small style=\"color: #000000;\"> File uploaded Successfully </small>",
                    customClass: 'swal-wide',
                    html: true
                });
                debugger;
                LoadStock();
                LoadPACK();
                LoadNOC();
                LoadPOD();
                LoadMISC();
            },
            error: function (response) {
                //  alert(response.statusText);
            },
        });
    });
    $("#btnVaultsearch").click(function () {
        var mawbsearch = $("#txtVaultmwab").val();
        var statusearch = $("#ddlVaultstatus").val();

        debugger;
        if (statusearch == "" && mawbsearch == "") {
            //alert("Please select status or enter MAWB no.");
            swal({
                title: "<small style=\"color: #000000;\"> Please select status or enter MAWB no. </small>",
                customClass: 'swal-wide',
                html: true
            });
        }
        else {
            showPageLoadingSpinner();
            $.ajax({
                url: "./SearchVault_Status",
                type: "POST",
                data: { statusearch: statusearch, mawbno: mawbsearch },
                dataType: "json",
                success: function (response) {
                    hidePageLoadingSpinner();
                    debugger
                    var entityGrid = $("#Vaultgrid").data("kendoGrid");
                    var data = JSON.parse(response);
                    var dataList = [];
                    if (response.length != 0) {
                        for (var i = 0; i < data.length; i++) {
                            var d = data[i];
                            d.TransferDate = convertISTDate(new Date(data[i].TransferDate));
                            dataList.push(d);
                        }
                    }
                    else {
                        dataList.push(response);
                    }
                    entityGrid.dataSource.data(dataList);

                },
                error: function (response) {
                    hidePageLoadingSpinner();
                    swal({
                        title: "<small style=\"color: #000000;\"> Error. </small>",
                        customClass: 'swal-wide',
                        html: true
                    });
                    debugger;
                },
            });
        }
    });
    $("#btnViewVaultShipment").click(function () {
        debugger;
        var entityGrid = $("#grdopenvault").data("kendoGrid");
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
                    $(".btnVaultNext").remove();
                    var r = $('<button type="button" class="btn btn-next btnVaultNext">Next</button>');
                    $(".RO-buttons").append(r);
                    var r = $('<button type="button" class="btn btn-previous btnVaultPrevious">previous</button>');
                    $(".RO-buttonsprevious").append(r);
                    $("#myVaultShipmentModal").modal('show');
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
    $(document).on('click', '.RO-buttons .btnVaultNext', function () {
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
    $(document).on('click', '.RO-buttonsprevious .btnVaultPrevious', function () {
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
    $("#btnVaultShipmentHeader").click(function () {
        debugger
        var statusid = $("#statusid").val();
        var entityGrid = $("#grdopenvault").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');
        var stCount = 0;

        if (statusid == "38") {
            stCount++;
        }
        if (statusid == "45") {
            stCount++;
        }
        if (statusid == "46") {
            stCount++;
        }
        if (stCount != 0) {
            if (next_step1) {
                // bind data 
                $(".shipperName").text(selectedItem.ShipperName);
                $(".ConsigneeName").text(selectedItem.ConsigneeName);
                $(".mawbno").text(selectedItem.mawbno);
                $(".hawbno").text(selectedItem.hawbno);
                $(".transferfromvault").text($("#ddlTransferFromVault").val());
                $(".transfertovault").text($("#ddlTransferToVault").val());
                $(".availQty").text(selectedItem.AvailableQty);
                $(".availweight").text(selectedItem.AvailableWeight);
                $(".transferQty").text($("#transfer_qty").val());
                $(".transferweight").text($("#transfer_weight").val());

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
        if (selectedItem != null) {
            $("#shipmentid_Guid").val(selectedItem.shipmentid_Guid);
            $("#hawbid_Guid").val(selectedItem.hawbid_Guid);
            var count = 0;
            if ($("#ddlTransferFromVault").val() == "") {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlTransferToVault").val() == "") {
                document.getElementById("ddlTransferToVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferToVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlcarrier").val() == "") {
                document.getElementById("ddlcarrier").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlcarrier").style.border = "1px solid #cccccc";
            }

            if ($("#ddlVehicleNo").val() == "") {
                $("#ddlVehicleNo").css("border", "1px solid red");
                count = count + 1;
            }
            //else {
            //    $("#ddlVehicleNo").css("border", "1px solid #cccccc");
            //}
            if (parseInt($("#transfer_qty").val()) == 0) {
                document.getElementById("transfer_qty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_qty").style.border = "1px solid #cccccc";
            }

            if (parseFloat($("#transfer_weight").val()).toFixed(2) == 0.00) {
                document.getElementById("transfer_weight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_weight").style.border = "1px solid #cccccc";
            }
            if ($("#transferdate").val() == "") {
                document.getElementById("transferdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transferdate").style.border = "1px solid #cccccc";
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

            if (parseInt(selectedItem.AvailableQty) < parseInt($("#transfer_qty").val())) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            if (selectedItem.AvailableWeight < $("#transfer_weight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var details = {
                parent_shipment_Guid: selectedItem.shipmentid_Guid,
                original_shipment_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                transfer_from_branchid: selectedItem.branchid,
                transfer_to_branchid: selectedItem.branchid,
                transfer_from_vault_Guid: $("#ddlTransferFromVault").val(),
                transfer_to_vault_Guid: $("#ddlTransferToVault").val(),
                carrier_Guid: $("#ddlcarrier").val(),
                transfer_qty: parseInt($("#transfer_qty").val()),
                transfer_weight: parseFloat($("#transfer_weight").val()).toFixed(2),
                transfer_weight_type_Guid: $("#transfer_weight_type").val(),
                vehicleid: $("#ddlVehicleNo").val(),
                selectedtransferdate: $("#transferdate").val(),
                statusid: 36,
                remarks: ($("#remarks").val() != null ? $("#remarks").val() : "")
            }

            if ($("#vaulttransfer_Guid").val() != "") {
                details.vaulttransfer_Guid = $("#vaulttransfer_Guid").val();
                $.ajax({
                    type: "POST",
                    url: "./UpdateVaultTransferHeader",
                    dataType: "json",
                    contentType: "application/json",
                    data: JSON.stringify({ obj: details }),
                    success: function (response) {
                        debugger
                        if (response == 0) {
                            if (next_step1) {

                                // bind data 
                                $(".shipperName").text(selectedItem.ShipperName);
                                $(".ConsigneeName").text(selectedItem.ConsigneeName);
                                $(".mawbno").text(selectedItem.mawbno);
                                $(".hawbno").text(selectedItem.hawbno);
                                $(".transferfromvault").text($("#ddlTransferFromVault").data("kendoDropDownList").text());
                                $(".transfertovault").text($("#ddlTransferToVault").data("kendoDropDownList").text());
                                $(".availQty").text(selectedItem.AvailableQty);
                                $(".availweight").text(selectedItem.AvailableWeight);
                                $(".transferQty").text($("#transfer_qty").val());
                                $(".transferweight").text($("#transfer_weight").val());

                                $.ajax({
                                    url: "./MyVaultPackinglist_Read",
                                    type: "POST",
                                    data: { shipmentId: selectedItem.shipmentid_Guid, hawbid: selectedItem.hawbid_Guid },
                                    dataType: "json",
                                    success: function (response1) {
                                        debugger;
                                        //bind packinglist
                                        var packingListGrid = $("#grdVaultpackinglist").data("kendoGrid");
                                        //  Console.log(response.data.Table4);
                                        //var data = JSON.parse(response);
                                        packingListGrid.dataSource.data(response1.Data);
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
                                title: "<small style=\"color: #000000;\"> " + response + " </small>",
                                customClass: 'swal-wide',
                                html: true

                            });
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
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "./InsertVaultTransferHeader",
                    dataType: "json",
                    contentType: "application/json",
                    data: JSON.stringify({ obj: details }),
                    success: function (response) {
                        debugger
                        if (response.ReturnValue == "0") {
                            $("#vaulttransfer_Guid").val(response.VaultTransferID);
                            next_step1 = true;
                            if (next_step1) {
                                // bind data 
                                $(".shipperName").text(selectedItem.ShipperName);
                                $(".ConsigneeName").text(selectedItem.ConsigneeName);
                                $(".mawbno").text(selectedItem.mawbno);
                                $(".hawbno").text(selectedItem.hawbno);
                                $(".transferfromvault").text($("#ddlTransferFromVault").data("kendoDropDownList").text());
                                $(".transfertovault").text($("#ddlTransferToVault").data("kendoDropDownList").text());
                                $(".availQty").text(selectedItem.AvailableQty);
                                $(".availweight").text(selectedItem.AvailableWeight);
                                $(".transferQty").text($("#transfer_qty").val());
                                $(".transferweight").text($("#transfer_weight").val());

                                $.ajax({
                                    url: "./MyVaultPackinglist_Read",
                                    type: "POST",
                                    data: { shipmentId: selectedItem.shipmentid_Guid, hawbid: selectedItem.hawbid_Guid },
                                    dataType: "json",
                                    success: function (response1) {
                                        debugger;
                                        //bind packinglist
                                        var packingListGrid = $("#grdVaultpackinglist").data("kendoGrid");
                                        //  Console.log(response.data.Table4);
                                        //var data = JSON.parse(response);
                                        packingListGrid.dataSource.data(response1.Data);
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
            }


        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

    });
    $("#btnVaultPackingList_Next").click(function () {
        debugger
        var statusid = $("#statusid").val();
        var VaultpckGrid = $("#grdVaultpackinglist").data("kendoGrid");
        var entityGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (VaultpckGrid.dataSource.data().length == 0 && entityGrid.dataSource.data().length == 0) {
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
        if (statusid == "38") {
            stCount++;
        }
        if (statusid == "45") {
            stCount++;
        }
        if (statusid == "46") {
            stCount++;
        }
        if (stCount != 0) {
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
        debugger
        var VaultQty = parseInt($("#transfer_qty").val());
        var VaultWt = Number(parseFloat($("#transfer_weight").val()).toFixed(2));
        var pckQty = 0;
        var pckWt = Number(parseFloat(0));
        if (entityGrid.dataSource.data().length != 0) {
            var pckList = [];
            for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {

                pckWt += Number(parseFloat(entityGrid.dataSource.data()[i].weight).toFixed(2));

                var details = {
                    packinglistid: entityGrid.dataSource.data()[i].packinglistid,
                    Vaultpackinglistid: entityGrid.dataSource.data()[i].Vaultpackinglistid,
                    shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                    vaulttransfer_Guid: $("#vaulttransfer_Guid").val(),
                    hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                    barno: entityGrid.dataSource.data()[i].barno,
                    weight: entityGrid.dataSource.data()[i].weight,
                    weight_UOM_Guid: entityGrid.dataSource.data()[i].weight_UOM_Guid,
                    brand: entityGrid.dataSource.data()[i].brand,
                    boxmark: entityGrid.dataSource.data()[i].boxmark,
                    fineness: entityGrid.dataSource.data()[i].fineness,
                    statusid: entityGrid.dataSource.data()[i].statusid,
                    action: entityGrid.dataSource.data()[i].action
                }
                pckList.push(details);
            }
            if (VaultWt != pckWt) {
                swal({
                    title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with Transfer Qty & Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            $.ajax({
                url: "./InsertVaultTransferPackingList",
                type: "POST",
                data: { obj: pckList },
                dataType: "json",
                success: function (response) {
                    debugger
                    next_step1 = true;
                    entityGrid.dataSource.data(response);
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
        }
        //else {
        //    swal({
        //        title: "<small style=\"color: #000000;\"> Packing list Required</small>",
        //        customClass: 'swal-wide',
        //        html: true

        //    });
        //    return false;
        //}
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
    $("#btnvaultsavedraft").click(function () {
        debugger
        var entityshipGrid = $("#grdopenvault").data("kendoGrid");
        var selectedItem = entityshipGrid.dataItem(entityshipGrid.select());
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (selectedItem != null) {
            $("#shipmentid_Guid").val(selectedItem.shipmentid_Guid);
            $("#hawbid_Guid").val(selectedItem.hawbid_Guid);
            var count = 0;
            if ($("#ddlTransferFromVault").val() == "") {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlTransferToVault").val() == "") {
                document.getElementById("ddlTransferToVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferToVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlcarrier").val() == "") {
                document.getElementById("ddlcarrier").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlcarrier").style.border = "1px solid #cccccc";
            }

            if ($("#ddlVehicleNo").val() == "") {
                $("#ddlVehicleNo").css("border", "1px solid red");
                count = count + 1;
            }
            //else {
            //    $("#ddlVehicleNo").css("border", "1px solid #cccccc");
            //}
            if (parseInt($("#transfer_qty").val()) == 0) {
                document.getElementById("transfer_qty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_qty").style.border = "1px solid #cccccc";
            }

            if (parseFloat($("#transfer_weight").val()).toFixed(2) == 0.00) {
                document.getElementById("transfer_weight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_weight").style.border = "1px solid #cccccc";
            }
            if ($("#transferdate").val() == "") {
                document.getElementById("transferdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transferdate").style.border = "1px solid #cccccc";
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

            if (parseInt(selectedItem.AvailableQty) < parseInt($("#transfer_qty").val())) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            if (selectedItem.AvailableWeight < $("#transfer_weight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var details = {
                parent_shipment_Guid: selectedItem.shipmentid_Guid,
                original_shipment_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                transfer_from_branchid: selectedItem.branchid,
                transfer_to_branchid: selectedItem.branchid,
                transfer_from_vault_Guid: $("#ddlTransferFromVault").val(),
                transfer_to_vault_Guid: $("#ddlTransferToVault").val(),
                carrier_Guid: $("#ddlcarrier").val(),
                transfer_qty: parseInt($("#transfer_qty").val()),
                transfer_weight: parseFloat($("#transfer_weight").val()).toFixed(2),
                transfer_weight_type_Guid: $("#transfer_weight_type").val(),
                vehicleid: $("#ddlVehicleNo").val(),
                selectedtransferdate: $("#transferdate").val(),
                statusid: 36,
                remarks: ($("#remarks").val() != null ? $("#remarks").val() : ""),
                vaulttransfer_Guid: $("#vaulttransfer_Guid").val()
            }

            var entityGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
            var VaultQty = parseInt($("#transfer_qty").val());
            var VaultWt = Number(parseFloat($("#transfer_weight").val()).toFixed(2));
            var pckQty = 0;
            var pckWt = Number(parseFloat(0));
            if (entityGrid.dataSource.data().length != 0) {
                var pckList = [];
                for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {

                    pckWt += Number(parseFloat(entityGrid.dataSource.data()[i].weight).toFixed(2));

                    var pckdetails = {
                        packinglistid: entityGrid.dataSource.data()[i].packinglistid,
                        Vaultpackinglistid: entityGrid.dataSource.data()[i].Vaultpackinglistid,
                        shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                        vaulttransfer_Guid: $("#vaulttransfer_Guid").val(),
                        hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                        barno: entityGrid.dataSource.data()[i].barno,
                        weight: entityGrid.dataSource.data()[i].weight,
                        weight_UOM_Guid: entityGrid.dataSource.data()[i].weight_UOM_Guid,
                        brand: entityGrid.dataSource.data()[i].brand,
                        boxmark: entityGrid.dataSource.data()[i].boxmark,
                        fineness: entityGrid.dataSource.data()[i].fineness,
                        statusid: entityGrid.dataSource.data()[i].statusid,
                        action: entityGrid.dataSource.data()[i].action
                    }
                    pckList.push(pckdetails);
                }
                if (VaultWt != pckWt) {
                    swal({
                        title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with Transfer Qty & Weight </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                }
            }
            debugger
            var data = {
                header: details,
                pckList: pckList
            }
            $.ajax({
                type: "POST",
                url: "./saveVaultCommonData",
                dataType: "json",
                data: { obj: data },
                success: function (response) {
                    if (response.ReturnValue == "0") {
                        $("#vaulttransfer_Guid").val(response.VaultTransferID);
                        $("#btnvaultsubmitreq").show();
                        $("#btnvaultsubmitapproved").show();

                        swal({
                            title: "<small style=\"color: #000000;\">Data Save Successfully </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                    else {
                        swal({
                            title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                },
                error: function (response) {
                    debugger;
                    swal({
                        title: "<small style=\"color: #000000;\"> Error occure. </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                },
            });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }
    });
    $("#btnvaultsubmitreq").click(function () {
        var entityshipGrid = $("#grdopenvault").data("kendoGrid");
        var selectedItem = entityshipGrid.dataItem(entityshipGrid.select());
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (selectedItem != null) {
            $("#shipmentid_Guid").val(selectedItem.shipmentid_Guid);
            $("#hawbid_Guid").val(selectedItem.hawbid_Guid);
            var count = 0;
            if ($("#ddlTransferFromVault").val() == "") {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlTransferToVault").val() == "") {
                document.getElementById("ddlTransferToVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferToVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlcarrier").val() == "") {
                document.getElementById("ddlcarrier").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlcarrier").style.border = "1px solid #cccccc";
            }

            if ($("#ddlVehicleNo").val() == "") {
                $("#ddlVehicleNo").css("border", "1px solid red");
                count = count + 1;
            }
            //else {
            //    $("#ddlVehicleNo").css("border", "1px solid #cccccc");
            //}
            if (parseInt($("#transfer_qty").val()) == 0) {
                document.getElementById("transfer_qty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_qty").style.border = "1px solid #cccccc";
            }

            if (parseFloat($("#transfer_weight").val()).toFixed(2) == 0.00) {
                document.getElementById("transfer_weight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_weight").style.border = "1px solid #cccccc";
            }
            if ($("#transferdate").val() == "") {
                document.getElementById("transferdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transferdate").style.border = "1px solid #cccccc";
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

            if (parseInt(selectedItem.AvailableQty) < parseInt($("#transfer_qty").val())) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            if (selectedItem.AvailableWeight < $("#transfer_weight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var details = {
                parent_shipment_Guid: selectedItem.shipmentid_Guid,
                original_shipment_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                transfer_from_branchid: selectedItem.branchid,
                transfer_to_branchid: selectedItem.branchid,
                transfer_from_vault_Guid: $("#ddlTransferFromVault").val(),
                transfer_to_vault_Guid: $("#ddlTransferToVault").val(),
                carrier_Guid: $("#ddlcarrier").val(),
                transfer_qty: parseInt($("#transfer_qty").val()),
                transfer_weight: parseFloat($("#transfer_weight").val()).toFixed(2),
                transfer_weight_type_Guid: $("#transfer_weight_type").val(),
                vehicleid: $("#ddlVehicleNo").val(),
                selectedtransferdate: $("#transferdate").val(),
                statusid: 37,
                remarks: ($("#remarks").val() != null ? $("#remarks").val() : ""),
                vaulttransfer_Guid: $("#vaulttransfer_Guid").val()
            }

            var entityGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
            var VaultQty = parseInt($("#transfer_qty").val());
            var VaultWt = Number(parseFloat($("#transfer_weight").val()).toFixed(2));
            var pckQty = 0;
            var pckWt = Number(parseFloat(0));
            if (entityGrid.dataSource.data().length != 0) {
                var pckList = [];
                for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {

                    pckWt += Number(parseFloat(entityGrid.dataSource.data()[i].weight).toFixed(2));

                    var pckdetails = {
                        packinglistid: entityGrid.dataSource.data()[i].packinglistid,
                        Vaultpackinglistid: entityGrid.dataSource.data()[i].Vaultpackinglistid,
                        shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                        vaulttransfer_Guid: $("#vaulttransfer_Guid").val(),
                        hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                        barno: entityGrid.dataSource.data()[i].barno,
                        weight: entityGrid.dataSource.data()[i].weight,
                        weight_UOM_Guid: entityGrid.dataSource.data()[i].weight_UOM_Guid,
                        brand: entityGrid.dataSource.data()[i].brand,
                        boxmark: entityGrid.dataSource.data()[i].boxmark,
                        fineness: entityGrid.dataSource.data()[i].fineness,
                        statusid: entityGrid.dataSource.data()[i].statusid,
                        action: entityGrid.dataSource.data()[i].action
                    }
                    pckList.push(pckdetails);
                }
                if (VaultWt != pckWt) {
                    swal({
                        title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with Transfer Qty & Weight </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                }
            }
            //else {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Packing list Required</small>",
            //        customClass: 'swal-wide',
            //        html: true

            //    });
            //    return false;
            //}
            //var files = $(".vaultfile").val();

            //if (files == '') {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Please Upload All Document. </small>",
            //        customClass: 'swal-wide',
            //        html: true
            //    });
            //    return false;
            //}

            var data = {
                header: details,
                pckList: pckList
            }
            $.ajax({
                type: "POST",
                url: "./saveVaultCommonData",
                dataType: "json",
                data: { obj: data },
                success: function (response) {
                    if (response.ReturnValue == "0") {
                        $("#vaulttransfer_Guid").val(response.VaultTransferID);
                        $("#btnvaultsavedraft").hide();
                        $("#btnvaultsubmitreq").hide();
                        $("#btnvaultapproved").show();
                        $("#btnvaultsubmitapproved").show();

                        swal({
                            title: "<small style=\"color: #000000;\">Data Save Successfully </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                    else {
                        swal({
                            title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                },
                error: function (response) {
                    debugger;
                    swal({
                        title: "<small style=\"color: #000000;\"> Error occure. </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                },
            });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }
    });
    $("#btnvaultsubmitapproved").click(function () {
        var entityshipGrid = $("#grdopenvault").data("kendoGrid");
        var selectedItem = entityshipGrid.dataItem(entityshipGrid.select());
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (selectedItem != null) {
            $("#shipmentid_Guid").val(selectedItem.shipmentid_Guid);
            $("#hawbid_Guid").val(selectedItem.hawbid_Guid);
            var count = 0;
            if ($("#ddlTransferFromVault").val() == "") {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlTransferToVault").val() == "") {
                document.getElementById("ddlTransferToVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferToVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlcarrier").val() == "") {
                document.getElementById("ddlcarrier").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlcarrier").style.border = "1px solid #cccccc";
            }

            if ($("#ddlVehicleNo").val() == "") {
                $("#ddlVehicleNo").css("border", "1px solid red");
                count = count + 1;
            }
            //else {
            //    $("#ddlVehicleNo").css("border", "1px solid #cccccc");
            //}
            if (parseInt($("#transfer_qty").val()) == 0) {
                document.getElementById("transfer_qty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_qty").style.border = "1px solid #cccccc";
            }

            if (parseFloat($("#transfer_weight").val()).toFixed(2) == 0.00) {
                document.getElementById("transfer_weight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_weight").style.border = "1px solid #cccccc";
            }
            if ($("#transferdate").val() == "") {
                document.getElementById("transferdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transferdate").style.border = "1px solid #cccccc";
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

            if (parseInt(selectedItem.AvailableQty) < parseInt($("#transfer_qty").val())) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            if (selectedItem.AvailableWeight < $("#transfer_weight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }


            var details = {
                parent_shipment_Guid: selectedItem.shipmentid_Guid,
                original_shipment_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                transfer_from_branchid: selectedItem.branchid,
                transfer_to_branchid: selectedItem.branchid,
                transfer_from_vault_Guid: $("#ddlTransferFromVault").val(),
                transfer_to_vault_Guid: $("#ddlTransferToVault").val(),
                carrier_Guid: $("#ddlcarrier").val(),
                transfer_qty: parseInt($("#transfer_qty").val()),
                transfer_weight: parseFloat($("#transfer_weight").val()).toFixed(2),
                transfer_weight_type_Guid: $("#transfer_weight_type").val(),
                vehicleid: $("#ddlVehicleNo").val(),
                selectedtransferdate: $("#transferdate").val(),
                statusid: 38,
                remarks: ($("#remarks").val() != null ? $("#remarks").val() : ""),
                vaulttransfer_Guid: $("#vaulttransfer_Guid").val()
            }

            var entityGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
            var VaultQty = parseInt($("#transfer_qty").val());
            var VaultWt = Number(parseFloat($("#transfer_weight").val()).toFixed(2));
            var pckQty = 0;
            var pckWt = Number(parseFloat(0));
            if (entityGrid.dataSource.data().length != 0) {
                var pckList = [];
                for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {

                    pckWt += Number(parseFloat(entityGrid.dataSource.data()[i].weight).toFixed(2));

                    var pckdetails = {
                        packinglistid: entityGrid.dataSource.data()[i].packinglistid,
                        Vaultpackinglistid: entityGrid.dataSource.data()[i].Vaultpackinglistid,
                        shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                        vaulttransfer_Guid: $("#vaulttransfer_Guid").val(),
                        hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                        barno: entityGrid.dataSource.data()[i].barno,
                        weight: entityGrid.dataSource.data()[i].weight,
                        weight_UOM_Guid: entityGrid.dataSource.data()[i].weight_UOM_Guid,
                        brand: entityGrid.dataSource.data()[i].brand,
                        boxmark: entityGrid.dataSource.data()[i].boxmark,
                        fineness: entityGrid.dataSource.data()[i].fineness,
                        statusid: entityGrid.dataSource.data()[i].statusid,
                        action: entityGrid.dataSource.data()[i].action
                    }
                    pckList.push(pckdetails);
                }
                if (VaultWt != pckWt) {
                    swal({
                        title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with Transfer Qty & Weight </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                }
            }
            //else {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Packing list Required</small>",
            //        customClass: 'swal-wide',
            //        html: true

            //    });
            //    return false;
            //}
            //var files = $(".vaultfile").val();

            //if (files == '') {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Please Upload All Document. </small>",
            //        customClass: 'swal-wide',
            //        html: true
            //    });
            //    return false;
            //}
            var data = {
                header: details,
                pckList: pckList
            }
            $.ajax({
                type: "POST",
                url: "./saveVaultCommonData",
                dataType: "json",
                data: { obj: data },
                success: function (response) {
                    if (response.ReturnValue == "0") {
                        $("#vaulttransfer_Guid").val(response.VaultTransferID);
                        $("#btnvaultsavedraft").hide();
                        $("#btnvaultsubmitreq").hide();
                        $("#btnvaultapproved").show();
                        $("#btnvaultsubmitapproved").show();

                        swal({
                            title: "<small style=\"color: #000000;\">Data Approved Successfully </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                    else {
                        swal({
                            title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                },
                error: function (response) {
                    debugger;
                    swal({
                        title: "<small style=\"color: #000000;\"> Error occure. </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                },
            });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }

    });
    $("#btnvaultapproved").click(function () {
        var entityshipGrid = $("#grdopenvault").data("kendoGrid");
        var selectedItem = entityshipGrid.dataItem(entityshipGrid.select());
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.v2');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        if (selectedItem != null) {
            $("#shipmentid_Guid").val(selectedItem.shipmentid_Guid);
            $("#hawbid_Guid").val(selectedItem.hawbid_Guid);
            var count = 0;
            if ($("#ddlTransferFromVault").val() == "") {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferFromVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlTransferToVault").val() == "") {
                document.getElementById("ddlTransferToVault").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlTransferToVault").style.border = "1px solid #cccccc";
            }
            if ($("#ddlcarrier").val() == "") {
                document.getElementById("ddlcarrier").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("ddlcarrier").style.border = "1px solid #cccccc";
            }

            if ($("#ddlVehicleNo").val() == "") {
                $("#ddlVehicleNo").css("border", "1px solid red");
                count = count + 1;
            }
            //else {
            //    $("#ddlVehicleNo").css("border", "1px solid #cccccc");
            //}
            if (parseInt($("#transfer_qty").val()) == 0) {
                document.getElementById("transfer_qty").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_qty").style.border = "1px solid #cccccc";
            }

            if (parseFloat($("#transfer_weight").val()).toFixed(2) == 0.00) {
                document.getElementById("transfer_weight").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transfer_weight").style.border = "1px solid #cccccc";
            }
            if ($("#transferdate").val() == "") {
                document.getElementById("transferdate").style.border = "1px solid red";
                count = count + 1;
            }
            else {
                document.getElementById("transferdate").style.border = "1px solid #cccccc";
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

            if (parseInt(selectedItem.AvailableQty) < parseInt($("#transfer_qty").val())) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Qty not be greater than Available Qty </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }
            if (selectedItem.AvailableWeight < $("#transfer_weight").val()) {
                swal({
                    title: "<small style=\"color: #000000;\"> Transfer Weight not be greater than Available Weight </small>",
                    customClass: 'swal-wide',
                    html: true

                });
                return false;
            }

            var details = {
                parent_shipment_Guid: selectedItem.shipmentid_Guid,
                original_shipment_Guid: selectedItem.shipmentid_Guid,
                hawbid_Guid: selectedItem.hawbid_Guid,
                transfer_from_branchid: selectedItem.branchid,
                transfer_to_branchid: selectedItem.branchid,
                transfer_from_vault_Guid: $("#ddlTransferFromVault").val(),
                transfer_to_vault_Guid: $("#ddlTransferToVault").val(),
                carrier_Guid: $("#ddlcarrier").val(),
                transfer_qty: parseInt($("#transfer_qty").val()),
                transfer_weight: parseFloat($("#transfer_weight").val()).toFixed(2),
                transfer_weight_type_Guid: $("#transfer_weight_type").val(),
                vehicleid: $("#ddlVehicleNo").val(),
                selectedtransferdate: $("#transferdate").val(),
                statusid: 38,
                remarks: ($("#remarks").val() != null ? $("#remarks").val() : ""),
                vaulttransfer_Guid: $("#vaulttransfer_Guid").val()
            }

            var entityGrid = $("#grdselectedVaultpackinglist").data("kendoGrid");
            var VaultQty = parseInt($("#transfer_qty").val());
            var VaultWt = Number(parseFloat($("#transfer_weight").val()).toFixed(2));
            var pckQty = 0;
            var pckWt = Number(parseFloat(0));
            if (entityGrid.dataSource.data().length != 0) {
                var pckList = [];
                for (var i = 0; i <= entityGrid.dataSource.data().length - 1; i++) {

                    pckWt += Number(parseFloat(entityGrid.dataSource.data()[i].weight).toFixed(2));

                    var pckdetails = {
                        packinglistid: entityGrid.dataSource.data()[i].packinglistid,
                        Vaultpackinglistid: entityGrid.dataSource.data()[i].Vaultpackinglistid,
                        shipmentid_Guid: entityGrid.dataSource.data()[i].shipmentid_Guid,
                        vaulttransfer_Guid: $("#vaulttransfer_Guid").val(),
                        hawbid_Guid: entityGrid.dataSource.data()[i].hawbid_Guid,
                        barno: entityGrid.dataSource.data()[i].barno,
                        weight: entityGrid.dataSource.data()[i].weight,
                        weight_UOM_Guid: entityGrid.dataSource.data()[i].weight_UOM_Guid,
                        brand: entityGrid.dataSource.data()[i].brand,
                        boxmark: entityGrid.dataSource.data()[i].boxmark,
                        fineness: entityGrid.dataSource.data()[i].fineness,
                        statusid: entityGrid.dataSource.data()[i].statusid,
                        action: entityGrid.dataSource.data()[i].action
                    }
                    pckList.push(pckdetails);
                }
                if (VaultWt != pckWt) {
                    swal({
                        title: "<small style=\"color: #000000;\"> Packing list Qty & Weight should match with Transfer Qty & Weight </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                    return false;
                }
            }
            //else {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Packing list Required</small>",
            //        customClass: 'swal-wide',
            //        html: true

            //    });
            //    return false;
            //}
            //var files = $(".vaultfile").val();

            //if (files == '') {
            //    swal({
            //        title: "<small style=\"color: #000000;\"> Please Upload All Document. </small>",
            //        customClass: 'swal-wide',
            //        html: true
            //    });
            //    return false;
            //}
            var data = {
                header: details,
                pckList: pckList
            }
            $.ajax({
                type: "POST",
                url: "./saveVaultCommonData",
                dataType: "json",
                data: { obj: data },
                success: function (response) {
                    if (response.ReturnValue == "0") {
                        $("#vaulttransfer_Guid").val(response.VaultTransferID);
                        $("#btnvaultsavedraft").hide();
                        $("#btnvaultsubmitreq").hide();
                        $("#btnvaultsubmitapproved").hide();
                        $("#btnvaultapproved").hide();
                        swal({
                            title: "<small style=\"color: #000000;\">Data Approved Successfully </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                    else {
                        swal({
                            title: "<small style=\"color: #000000;\"> Contact To Admin </small>",
                            customClass: 'swal-wide',
                            html: true

                        });
                    }
                },
                error: function (response) {
                    debugger;
                    swal({
                        title: "<small style=\"color: #000000;\"> Error occure. </small>",
                        customClass: 'swal-wide',
                        html: true

                    });
                },
            });
        }
        else {
            swal({
                title: "<small style=\"color: #000000;\"> please select any one record </small>",
                customClass: 'swal-wide',
                html: true

            });
            return false;
            // alert("please select record");
        }
    });
});


function cancelVaultTransfer() {

    debugger;
    var entityGrid = $("#Vaultgrid").data("kendoGrid");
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
                        url: "./VaultTransferCancel",
                        type: "POST",
                        data: { shipmentId: cancelItem.shipmentid },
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
function approvedVaultTransfer() {

    debugger;
    var entityGrid = $("#Vaultgrid").data("kendoGrid");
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
                        url: "./VaultTransferapproved",
                        type: "POST",
                        data: { shipmentId: approvedItem.shipmentid },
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
function rollbackVaultTransfer() {
    debugger;
    var entityGrid = $("#Vaultgrid").data("kendoGrid");
    var rollItem = entityGrid.dataItem(entityGrid.select());
    if (rollItem != null) {

        swal({
            title: "<small style=\"color: #000000;\"> Are you sure want to rollback? </small>",
            // text: "Your will not be able to recover this imaginary file!",
            //type: "warning",
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: "Yes",
            closeOnConfirm: false,
            customClass: 'swal-wide',
            html: true
        },

            function (isConfirm) {
                if (isConfirm) {

                    $.ajax({
                        url: "./VaultTransferRollBack",
                        type: "POST",
                        data: {
                            shipment_id: rollItem.shipmentid,
                            fromstatusid: rollItem.statusid
                        },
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
                            //   alert("Contact To Admin");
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
function VaultMove() {
    var grid1 = $("#grdVaultpackinglist").data("kendoGrid");
    var rows = grid1.select();

    if (rows != null) {
        rows.each(function (index, row) {
            var selectedRow = grid1.dataItem(row);
            //-move to grid2
            var grid2 = $("#grdselectedVaultpackinglist").data("kendoGrid");
            var ins = {
                packinglistid: selectedRow.packinglistid,
                Vaultpackinglistid: generateguid(),
                shipmentid_Guid: selectedRow.shipmentid_Guid,
                hawbid_Guid: selectedRow.hawbid_Guid,
                barno: selectedRow.barno,
                weight: selectedRow.weight,
                weight_UOM_Guid: selectedRow.weight_UOM_Guid,
                brand: selectedRow.brand,
                boxmark: selectedRow.boxmark,
                fineness: selectedRow.fineness,
                statusid: selectedRow.statusid,
                action: "NEW"
            }
            //var ins = { SrNo: selectedRow.SrNo, BarId: selectedRow.BarId, Weight: selectedRow.Weight }; //id=1,rating=9.2,year=1995,title="The Godfather"
            grid2.dataSource.insert(ins);
        });

        rows.each(function () {
            grid1.removeRow($(this).closest('tr'));
        });
    }
    else {
        swal({
            title: "<small style=\"color: #000000;\">please select Bar No</small>",
            customClass: 'swal-wide',
            html: true

        });
    }
}
function VaultReverse() {
    debugger
    var grid2 = $("#grdselectedVaultpackinglist").data("kendoGrid");
    var rows = grid2.select();
    if (rows != null) {
        rows.each(function (index, row) {
            var selectedRow = grid2.dataItem(row);
            //-move to grid2
            var grid1 = $("#grdVaultpackinglist").data("kendoGrid");
            grid1.dataSource.insert(selectedRow);
        });

        rows.each(function () {
            grid2.removeRow($(this).closest('tr'));
        });
    }
    else {
        swal({
            title: "<small style=\"color: #000000;\">please select Bar No</small>",
            customClass: 'swal-wide',
            html: true

        });
    }
}
function LoadStock() {


    //Mwab
    var progressbar_SHIPMWAB = $("#progressbar-VaultStock");//Bar
    var progressLabel_SHIPMWABlabel = $(".progress-VaultStocklabel");//Lable

    progressbar_SHIPMWAB.show();
    $("#progressbar-VaultStock").progressbar({
        //value: false,  
        change: function () {
            progressLabel_SHIPMWABlabel.text(
                progressbar_SHIPMWAB.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel_SHIPMWABlabel.text("Loading Completed!");
            progressbar_SHIPMWAB.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel_SHIPMWABlabel.text("");
            $("#lblVaultStock").text("Upload Sucessfully");
            progressbar_SHIPMWAB.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar_SHIPMWAB.progressbar("value") || 0;
        progressbar_SHIPMWAB.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}
function LoadPACK() {


    //Mwab
    var progressbar_SHIPMWAB = $("#progressbar-VaultPckList");//Bar
    var progressLabel_SHIPMWABlabel = $(".progress-VaultPckListlabel");//Lable

    progressbar_SHIPMWAB.show();
    $("#progressbar-VaultPckList").progressbar({
        //value: false,  
        change: function () {
            progressLabel_SHIPMWABlabel.text(
                progressbar_SHIPMWAB.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel_SHIPMWABlabel.text("Loading Completed!");
            progressbar_SHIPMWAB.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel_SHIPMWABlabel.text("");
            $("#lblVaultPckList").text("Upload Sucessfully");
            progressbar_SHIPMWAB.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar_SHIPMWAB.progressbar("value") || 0;
        progressbar_SHIPMWAB.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}
function LoadNOC() {


    //Mwab
    var progressbar_SHIPMWAB = $("#progressbar-VaultNOC");//Bar
    var progressLabel_SHIPMWABlabel = $(".progress-VaultNOClabel");//Lable

    progressbar_SHIPMWAB.show();
    $("#progressbar-VaultNOC").progressbar({
        //value: false,  
        change: function () {
            progressLabel_SHIPMWABlabel.text(
                progressbar_SHIPMWAB.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel_SHIPMWABlabel.text("Loading Completed!");
            progressbar_SHIPMWAB.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel_SHIPMWABlabel.text("");
            $("#lblVaultNOC").text("Upload Sucessfully");
            progressbar_SHIPMWAB.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar_SHIPMWAB.progressbar("value") || 0;
        progressbar_SHIPMWAB.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}
function LoadPOD() {


    //Mwab
    var progressbar_SHIPMWAB = $("#progressbar-VaultPOD");//Bar
    var progressLabel_SHIPMWABlabel = $(".progress-VaultPODlabel");//Lable

    progressbar_SHIPMWAB.show();
    $("#progressbar-VaultPOD").progressbar({
        //value: false,  
        change: function () {
            progressLabel_SHIPMWABlabel.text(
                progressbar_SHIPMWAB.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel_SHIPMWABlabel.text("Loading Completed!");
            progressbar_SHIPMWAB.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel_SHIPMWABlabel.text("");
            $("#lblVaultPOD").text("Upload Sucessfully");
            progressbar_SHIPMWAB.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar_SHIPMWAB.progressbar("value") || 0;
        progressbar_SHIPMWAB.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}
function LoadMISC() {


    //Mwab
    var progressbar_SHIPMWAB = $("#progressbar-VaultMISC");//Bar
    var progressLabel_SHIPMWABlabel = $(".progress-VaultMISClabel");//Lable

    progressbar_SHIPMWAB.show();
    $("#progressbar-VaultMISC").progressbar({
        //value: false,  
        change: function () {
            progressLabel_SHIPMWABlabel.text(
                progressbar_SHIPMWAB.progressbar("value") + "%");  // Showing the progress increment value in progress bar  
        },
        complete: function () {
            progressLabel_SHIPMWABlabel.text("Loading Completed!");
            progressbar_SHIPMWAB.progressbar("value", 0);  //Reinitialize the progress bar value 0  
            progressLabel_SHIPMWABlabel.text("");
            $("#lblVaultMISC").text("Upload Sucessfully");
            progressbar_SHIPMWAB.hide(); //Hiding the progress bar  
            //$('#Files').val('');
            //$('#FileBrowse').find("*").prop("disabled", false);
        }
    });
    function progress() {
        var val = progressbar_SHIPMWAB.progressbar("value") || 0;
        progressbar_SHIPMWAB.progressbar("value", val + 1);
        if (val < 99) {
            setTimeout(progress, 25);
        }
    }
    setTimeout(progress, 100);
}