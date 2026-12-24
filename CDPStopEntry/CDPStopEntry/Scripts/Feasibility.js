$(document).ready(function () {

    var today = new Date();
    var formattedToday = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear();
    var lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);
    var formattedLastMonth = (lastMonth.getMonth() + 1) + '/' + lastMonth.getDate() + '/' + lastMonth.getFullYear();
    $('#dateRangeFrom').val(formattedLastMonth);
    $('#dateRangeTo').val(formattedToday);
    var fromDate = $('#dateRangeFrom').val();

    $('#dateRangeFrom, #dateRangeTo').datepicker({
        format: 'mm/dd/yyyy',
        autoclose: true,
        todayHighlight: true,
    });

    $('#dateRangeTo').datepicker('option', 'minDate', fromDate);


    function applyFilters() {
        var fromDate = $('#dateRangeFrom').val();
        var toDate = $('#dateRangeTo').val();
        var selectedTabText = $('#nav-tab .nav-link.active').text().trim();
        var initialApi = $('#nav-tab .nav-link.active').text().trim();
        var fromDate = $('#dateRangeFrom').val();
        var toDate = $('#dateRangeTo').val();
        loadTabData(initialApi, fromDate, toDate);
        $('tbody tr').each(function () {
            var rowDateValue = $(this).find('td:last-child').text().trim();
            var rowApiValue = $(this).data('api');

            if (rowDateValue && rowApiValue === selectedTabText) {
                var rowDate = moment(rowDateValue, "DD-MM-YYYY HH:mm:ss");
                if (rowDate.isValid()) {
                    var dateInRange = (!fromDate || rowDate.isSameOrAfter(moment(fromDate, "MM/DD/YYYY"))) &&
                        (!toDate || rowDate.isSameOrBefore(moment(toDate, "MM/DD/YYYY").endOf('day')));

                    if (dateInRange) {
                        $(this).show();
                    } else {
                        $(this).hide();
                    }
                } else {
                    $(this).hide();
                }
            } else {
                $(this).hide();
            }
        });
        updateFilterStatus();
    }

    function loadTabData(api, fromDate, toDate) {
        $.ajax({
            url: '@Url.Action("Create", "Feasibility")',
            type: 'GET',
            data: {
                api: api,
                dateRangeFrom: fromDate,
                dateRangeTo: toDate
            },
            success: function (result) {
                $('#tabContent').html(result);
                if ($.fn.DataTable.isDataTable('#maintable')) {
                    $('#maintable').DataTable().destroy();
                }
                $('#maintable').DataTable({
                    responsive: true,
                    paging: true,
                    searching: true,
                    info: true
                });
            },
            error: function () {
                alert('Failed to load data.');
            }
        });
    }

    var initialApi = $('#nav-tab .nav-link.active').text().trim();
    var fromDate = $('#dateRangeFrom').val();
    var toDate = $('#dateRangeTo').val();
    loadTabData(initialApi, fromDate, toDate);
    updateFilterStatus();


    $('#nav-tab .nav-link').click(function () {
        var fromDate = $('#dateRangeFrom').val();
        var toDate = $('#dateRangeTo').val();
        var selectedTabText = $(this).text().trim();
        $('#nav-tab .nav-link').removeClass('active').removeAttr('disabled');
        $(this).addClass('active').attr('disabled', 'disabled');
        loadTabData(selectedTabText, fromDate, toDate);
    });

    $('#applyData').click(applyFilters);

    $('#resetData').click(function () {
        var selectedTabText = $('#nav-tab .nav-link.active').text().trim();
        var today = new Date();
        var formattedToday = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear();
        var lastMonth = new Date();
        lastMonth.setMonth(today.getMonth() - 1);
        var formattedLastMonth = (lastMonth.getMonth() + 1) + '/' + lastMonth.getDate() + '/' + lastMonth.getFullYear();
        $('#dateRangeFrom').val(formattedLastMonth);
        $('#dateRangeTo').val(formattedToday);
        var fromDate = $('#dateRangeFrom').val();
        var toDate = $('#dateRangeTo').val();
        $('#stopid').val() = "";
        $('#Feasible').val() = "";
        $('#uniqueid').val() = "";
        loadTabData(selectedTabText, fromDate, toDate);

        $('tbody tr').each(function () {
            var rowApiValue = $(this).data('api');
            if (rowApiValue === selectedTabText) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
        updateFilterStatus();
    });

    function updateFilterStatus() {
        var fromDate = $('#dateRangeFrom').val();
        var toDate = $('#dateRangeTo').val();
        var filterStatus = "No filter applied";
        if (fromDate && toDate) {
            filterStatus = fromDate + " to " + toDate + " filter applied";
        } else if (fromDate) {
            filterStatus = fromDate + " filter applied";
        } else if (toDate) {
            filterStatus = toDate + " filter applied";
        }
        $('#filterStatus').text(filterStatus);
    }

    $(document).on('click', '.view-row-details', function () {
        var rowData = $(this).closest('tr').find('td:not(:first-child)').map(function () {
            return $(this).text();
        }).get();
        var html = '<table class="table">';
        var headers = $('#maintable thead th:not(:first-child)').map(function () {
            return $(this).text();
        }).get();
        for (var i = 0; i < headers.length; i++) {
            html += '<tr><th>' + headers[i] + '</th><td>' + rowData[i] + '</td></tr>';
        }
        html += '</table>';
        $('#rowDetailsContent').html(html);
        $('#rowDetailsModal').modal('show');
    });

    $('#dateRangeFrom').datepicker({
        onSelect: function (date) {
            $('#dateRangeTo').datepicker('option', 'minDate', date);
        }
    });

    $('#dateRangeTo').datepicker({
        beforeShow: function () {
            var minDate = $('#dateRangeFrom').datepicker('getDate');
            $(this).datepicker('option', 'minDate', minDate);
        }
    });
});
var dateRangeFromOpen = false;
$('#dateRangeFrom').datepicker({
    onSelect: function () {
        dateRangeFromOpen = false;
        var selectedDate = $(this).val();
        if (selectedDate) {
            try {
                var parsedDate = $.datepicker.parseDate('mm/dd/yy', selectedDate);
                $('#dateRangeTo').datepicker('option', 'minDate', parsedDate);
            } catch (e) {
                console.error('Error parsing date:', e);
            }
        }
    },
    onClose: function () {
        dateRangeFromOpen = false;
        var selectedDate = $(this).val();
        if (selectedDate) {
            var parsedDate = $.datepicker.parseDate('mm/dd/yy', selectedDate);
            $('#dateRangeTo').datepicker('option', 'minDate', parsedDate);
        } else {
            $('#dateRangeTo').datepicker('option', 'minDate', null);
        }
    },
    beforeShow: function () {
        dateRangeFromOpen = true;
    },
    onHide: function () {
        if (!dateRangeFromOpen) {
            var minDate = $('#dateRangeFrom').val() ? $.datepicker.parseDate('mm/dd/yy', $('#dateRangeFrom').val()) : null;
            $('#dateRangeTo').datepicker('option', 'minDate', minDate);
        }
    }
});
$('#dateRangeTo').datepicker({
    beforeShow: function () {
        if (dateRangeFromOpen) {
            var minDate = $('#dateRangeFrom').val() ? $.datepicker.parseDate('mm/dd/yy', $('#dateRangeFrom').val()) : null;
            $(this).datepicker('option', 'minDate', minDate);
        } else {
            var minDate = $('#dateRangeFrom').val() ? $.datepicker.parseDate('mm/dd/yy', $('#dateRangeFrom').val()) : new Date();
            $(this).datepicker('option', 'minDate', minDate);
        }
    }
});
$('#search').on('keyup', function () {
    var table = $('#maintable').DataTable();
    table.search(this.value).draw();
});

$('#selectAll').change(function () {
    $('.tdcheckbox').prop('checked', $(this).prop('checked'));
    toggleDownloadButton();
});

$('.tdcheckbox').change(function () {
    if (!$(this).prop('checked')) {
        $('#selectAll').prop('checked', false);
    } else if ($('.tdcheckbox:checked').length === $('.tdcheckbox').length) {
        $('#selectAll').prop('checked', true);
    }
    toggleDownloadButton();
});

function toggleDownloadButton() {
    if ($('.tdcheckbox:checked').length > 0) {
        $('#downloadData').removeClass('disabled').removeAttr('disabled');
    } else {
        $('#downloadData').addClass('disabled').attr('disabled', 'disabled');
    }
}

function DownloadExcel() {
    var activeTabText = $('#nav-tab .nav-link.active').text().trim();
    var table = $('#maintable')[0];
    var headers = [];

    table.querySelectorAll('thead th:not(:first-child):not(:nth-child(2))').forEach(th => {
        headers.push(th.textContent.trim());
    });

    var data = [headers];

    $('#maintable tbody tr').each(function () {
        if ($(this).find('.tdcheckbox').prop('checked')) {
            var rowData = [];
            $(this).find('td:not(:first-child):not(:nth-child(2))').each(function () {
                rowData.push($(this).text().trim());
            });

            data.push(rowData);
        }
    });

    var ws = XLSX.utils.aoa_to_sheet(data);
    var wb = XLSX.utils.book_new();

    var currentDate = new Date();
    var formattedDate = currentDate.getDate() + '-' + (currentDate.getMonth() + 1) + '-' + currentDate.getFullYear();
    var formattedTime = currentDate.getHours() + '-' + currentDate.getMinutes() + '-' + currentDate.getSeconds();
    var fileName = formattedDate + ' ' + formattedTime + '.xlsx';

    XLSX.utils.book_append_sheet(wb, ws, 'Filtered Data');
    XLSX.writeFile(wb, fileName);
}

toggleDownloadButton();

document.getElementById('uploadFile').addEventListener('change', function () {
    var fileInput = this;
    var saveButton = document.getElementById('saveButton');
    if (fileInput.files.length > 0) {
        saveButton.style.display = 'inline-block';
    } else {
        saveButton.style.display = 'none';
    }
});

document.getElementById('uploadFile').addEventListener('change', function () {
    var fileInput = this;
    var saveButton = document.getElementById('saveButton');

    if (fileInput.files.length > 0) {
        var file = fileInput.files[0];
        var reader = new FileReader();

        reader.onload = function (e) {
            var data = new Uint8Array(e.target.result);
            var workbook = XLSX.read(data, { type: 'array' });
            var firstSheet = workbook.SheetNames[0];
            var worksheet = workbook.Sheets[firstSheet];
            var json = XLSX.utils.sheet_to_json(worksheet);

            if (json.length > 0) {
                saveButton.disabled = false;
            } else {
                saveButton.disabled = true;
            }
        };

        reader.readAsArrayBuffer(file);
    } else {
        saveButton.disabled = true;
    }
});
