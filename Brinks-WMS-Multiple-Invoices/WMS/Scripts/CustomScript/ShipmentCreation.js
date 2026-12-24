
    function isNumberKey(evt) {
        var charCode = (evt.which) ? evt.which : event.keyCode
        if (charCode > 31 && (charCode < 48 || charCode > 57))
            return false;

        return true;
    }
    function fnbtnOpenShipment() {

        var entityGrid = $("#gridshipcreation").data("kendoGrid");
        var selectedItem = entityGrid.dataItem(entityGrid.select());
        // var id = 'A8733DEB-C419-4F32-B5C1-B31A3D912978';
        if (selectedItem != null) {
        $.ajax({
            url: "./getShipmentDetails",
            type: "POST",
            data: { shipmentID: selectedItem.shipmentid },
            dataType: "json",
            success: function (response) {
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
                $("#txtflight").val(flightDetails[0].flightno);
                $("#hdnflightguid").val(flightDetails[0].flight_Guid);
                //bind shipment header details
                var shipmentHeader = JSON.parse(response[0]);
                $("#shipmentid").val(shipmentHeader[0].shipmentid);
                $("input[name=SelectedModeTransfers][value='" + shipmentHeader[0].modeoftransportid_Guid + "']").prop("checked", true);
                $("input[name=Selectedshipmentype][value='" + shipmentHeader[0].shipmenttypeid_Guid + "']").prop("checked", true);
                $("input[name=Selectedshipmentcontrol][value='" + shipmentHeader[0].shipmentcontroller_Guid + "']").prop("checked", true);
                $("#txtmawabno").val(shipmentHeader[0].mawbno);
                $("#scheduledate").val(shipmentHeader[0].schedule_arrival_date.toString("dd-mm-yyyyy"));
                $("#ExeDate").val(shipmentHeader[0].executiondate.toString("dd-mm-yyyyy"));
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
                $("#invoice_date").val(shipmentHeader[0].invoicedate.toString("dd-mm-yyyyy"));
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


                $("#myShipmentModal").modal('show');
            },
            error: function (response) {
                alert("Contact To Admin");
            }

        });

    }
        else {
        alert("please select record");
    }

}
    function dataBound() {
        this.expandRow(this.tbody.find("tr.k-master-row").first());
    }

    function cancelshipment() {
        debugger;
        var entityGrid = $("#gridshipcreation").data("kendoGrid");
        var cancelItem = entityGrid.dataItem(entityGrid.select());
        if (cancelItem != null) {
        $.ajax({
            url: "./ShipmentCancel",
            type: "POST",
            data: { shipment_id: cancelItem.shipmentid },
            dataType: "json",
            success: function (response) {
                debugger;
                alert(response);
                entityGrid.dataSource.read();
            },
            error: function (response) {
                alert("Contact To Admin");
            },
        })
    }
    else {
        alert("Please select any row");
    }

    }

    function approvedshipment() {
        debugger;
        var entityGrid = $("#gridshipcreation").data("kendoGrid");
        var approvedItem = entityGrid.dataItem(entityGrid.select());
        if (approvedItem != null) {
        $.ajax({
            url: "./Shipmentapproved",
            type: "POST",
            data: { shipment_id: approvedItem.shipmentid },
            dataType: "json",
            success: function (response) {
                debugger;
                alert(response);
                entityGrid.dataSource.read();
            },
            error: function (response) {
                alert("Contact To Admin");
            },
        })
    }
    else {
        alert("Please select any row");
    }

    }

    function rollbackshipment() {
        debugger;
        var entityGrid = $("#gridshipcreation").data("kendoGrid");
        var rollItem = entityGrid.dataItem(entityGrid.select());
        if (rollItem != null) {
        $.ajax({
            url: "./ShipmentRollBack",
            type: "POST",
            data: {
                shipment_id: rollItem.shipmentid,
                fromstatusid: rollItem.statusid
            },
            dataType: "json",
            success: function (response) {
                debugger;
                alert(response);
                entityGrid.dataSource.read();
            },
            error: function (response) {
                alert("Contact To Admin");
            },
        })
    }
    else {
        alert("Please select any row");
    }
    }
    $(document).ready(function () {

        //$('#myShipmentModal').on('hidden.bs.modal', function (e) {
        // // do something...
        //})
        //show new requet page
        $("#btnNewRequest").click(function () {
            debugger
            $.ajax({
                url: "./Index",
                type: "GET",
                dataType: 'html',
                success: function (response) {
                    debugger
                    $("#myShipmentModal .modal-body").html(response);
                   // $('#myShipmentModal').modal('toggle');
                    $("#myShipmentModal").modal();
                },
                error: function (response) {

                    alert("Error");
                    debugger;
                },
            });

        });

        //get data on search button

        $("#btnsearch").click(function () {
            debugger;

            var mawbsearch = $("#txtmwab").val();
            var statusearch = $("#ddlstatus").val();

            debugger;
            if (statusearch == "" && mawbsearch == "") {
                alert("Please select status or enter MAWB no.");
            }
            else {
                $.ajax({
                    url: "./SearchShipmet_Status",
                    type: "POST",
                    data: { statusearch: statusearch, mawbno: mawbsearch },
                    dataType: "json",
                    success: function (response) {
                        debugger
                        var entityGrid = $("#gridshipcreation").data("kendoGrid");
                        var data = JSON.parse(response);
                        entityGrid.dataSource.data(data);
                    },
                    error: function (response) {

                        alert("Error");
                        debugger;
                    },
                });
            }
        });



        //var shipstatuswindow = $("#shipstatuswindow"),
        // undodelivery = $(".status");
        //$("#gridshipcreation").on("click", ".status", function () {
        // // undo.click(function () {

        // var statusdelivery = $(this).text();
        // mydeliveryWindow.data("kendoWindow").center().open();
        // undodelivery.fadeOut();
        //});

        var shipstatuswindow = $("#shipstatuswindow");
        var undo = $(".status");

        $("#gridshipcreation").on("click", ".status", function () {

            var status = $(this).text();
            shipstatuswindow.data("kendoWindow").center().open();
        });
        var customstatuswindow = $("#customstatuswindow");
        $("#gridshipcreation").on("click", "#btncustom", function () {

            var status = $(this).text();
            customstatuswindow.data("kendoWindow").center().open();
        });

        //$("#btnShipmentRollBack").click(function () {
        // alert("You Want to Rollback");
        //});
        function onClose() {
            undodelivery.fadeIn();
        }

        shipstatuswindow.kendoWindow({
            modal: true,
            width: "600px",
            title: "Edit Status",
            visible: false,
            actions: [
                //"Minimize",
                //"Maximize",
                "Close"
            ],
            // close: onClose
        });//.data("kendoWindow").center().open();
        customstatuswindow.kendoWindow({
            modal: true,
            width: "600px",
            title: "Rollback Status",
            visible: false,
            actions: [
                //"Minimize",
                //"Maximize",
                "Close"
            ],
            // close: onClose
        });//.data("kendoWindow").center().open();
        //function onClose() {
        // undodelivery.fadeIn();
        //}

        //myWindow.kendoWindow({
        // modal: true,
        // width: "600px",
        // title: "Edit Status",
        // visible: false,
        // actions: [
        // //"Minimize",
        // //"Maximize",
        // "Close"
        // ],
        // close: onClose
        //});//.data("kendoWindow").center().open();
    });
