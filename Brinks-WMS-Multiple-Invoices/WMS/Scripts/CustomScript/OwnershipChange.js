$(document).ready(function () {

    $("#btnViewVaultShipment").click(function () {
        debugger;
        var entityGrid = $("#grdopenShipment").data("kendoGrid");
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
                    var r1 = $('<button type="button" class="btn btn-next btnVaultNext">Next</button>');
                    $(".RO-buttons").append(r1);
                    var r2 = $('<button type="button" class="btn btn-previous btnVaultPrevious">previous</button>');
                    $(".RO-buttonsprevious").append(r2);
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
});
    