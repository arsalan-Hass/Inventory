var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
     var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadEvents(OldState);
})

function LoadEvents(State) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllEventsTypes',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListEventType .k-grid-content table tr').length == 0)
                        $('#DivListEventType .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });



    $("#DivListEventType").kendoGrid({
       
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#ServiceTypeListTemplate").html()),
        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)

        },

        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },

        columns: [
            
            {
                field: "EventsCode",
                title: Code,
                width: 80,
               filterable: {
                     cell: {
                         delay: 10,
                         showOperators: false,
                         operator: "contains",
                         template: function (e) {
                             e.element.addClass("k-textbox")
                         }
                     }
                 }
            },
            {
                field: "EventsName",
                title: EventName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            },
         
            {
                field: "EventsDate",
                title: EventDate,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    },
                    operators: {
                        string: {
                            eq: "Equal to",

                        }
                    }
                }
            },
            {
                field: "Remarks",
                title: PORemarks,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            },
            {

                title: Action,
                width: 90,
                headerAttributes: {
                    "class": "table-header-cell",
                    "style": "text-align: center"
                }

            }
        ],


    });


}

function EventTypeClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/EventType/AddEdit?id=" + ItemId, '_blank');
    }
}

function ConfirmDeleteEventType(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertEventsTypeDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertEventsTypeDelete').find('#btnYes').attr("onclick", "EventsTypeDelete(" + ItemId + ")")
        $('#CustomAlertEventsTypeDelete').modal('show');
    }
}

function EventsTypeDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteEventsType',
        data: { Id: id },
        success: function (data) {
            
            if (data.result == true) {
                $("#DivListEventType").data('kendoGrid').dataSource.read()
                //LoadEvents();
            }
            else {
                $('#CustomEventsTypeAlert').find('#divAlertMessage').html(AlreadyMsg);
                $('#CustomEventsTypeAlert').modal('show');
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function ActionButtons(actions) {
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {

        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsEventsId').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertEventsTypeDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertEventsTypeDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertEventsTypeDelete').modal('show');

            $('#CustomAlertEventsTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertEventsTypeDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertEventsTypeDelete').find('#btnYes').html('Yes');
            $('#CustomAlertEventsTypeDelete').modal('show');

            $('#CustomAlertEventsTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomEventsTypeAlert').modal('show');
        $('#CustomEventsTypeAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        
        $('#CustomEventsTypeAlert').modal('show');
        $('#CustomEventsTypeAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomEventsTypeAlert').find('#btnOk').attr('onclick', "$('#CustomEventsTypeAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsEventsId').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'UnitAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomEventsTypeAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomEventsTypeAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomEventsTypeAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomEventsTypeAlert').modal('show');
                        $('#CustomEventsTypeAlert').find('#divAlertMessage').html(data);
                        HidePreLoader();
                    }

                },
                error: function (xhr, status, error) {
                    HidePreLoader();
                    var err = eval("(" + xhr.responseText + ")");
                    console.log(err.message);
                }
            });
        }

    } else {
        HidePreLoader();

        $('#CustomEventsTypeAlert').modal('show');
        $('#CustomEventsTypeAlert').find('#divAlertMessage').html(Atleastone);
    }


}

function btnStatus_complete_callback() {
    $('#CustomEventsTypeAlert').modal('hide');
    $("#DivListEventType").data('kendoGrid').dataSource.read();
    //LoadEvents();
};

function SaveGridState(e) {
    localStorage.page = JSON.stringify(e.page())
    localStorage.filter = JSON.stringify(e.filter())
    localStorage.sort = JSON.stringify(e.sort())


}

function GetGridState() {
    var page = '';
    var sort = '';
    var filter = '';
    if (localStorage.page && localStorage.page != "undefined") {
        page = JSON.parse(localStorage.page);
    }
    if (localStorage.sort && localStorage.sort != "undefined") {
        sort = JSON.parse(localStorage.sort);
    }
    if (localStorage.filter && localStorage.filter != "undefined") {
        filter = JSON.parse(localStorage.filter);
    }
    return { page, filter, sort }
}
