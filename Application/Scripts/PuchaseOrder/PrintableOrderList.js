var dataSource1;
var lastRowIndex;
var dataSource;
var MergeOrderId = "";
var SupplierTypes_ = "";
var SearchID = "";
var EventName = "";
var _IsItemAssetChecked = "";
var Selection = [];
$(document).ready(function () {
    _IsItemAssetChecked = "Items";
     localStorage.clear();
     LoadGrid();
    //var grid = $("#PendingOrdergrid").data("kendoGrid");
    //grid.bind("detailExpand", grid_detailExpand);
    //grid.hideColumn(0);
    //CheckholidaySortingPaging();
    $("#_Supplier , #Expression").kendoDropDownList({
        filter: "contains",

    });
    $("#_OrderList ,#_EventNameList").kendoDropDownList({
        filter: "contains",

    });
    $('#UpateQuanity').on('keypress', function (event) {
        return (((event.which > 45) && (event.which < 58)) || (event.which == 13));
    });
    $('#UpdateRate').on('keypress', function (event) {
        return (((event.which > 45) && (event.which < 58)) || (event.which == 13));
    });

    $('#isChecked').change(function (event) {
        if ($(this).is(':checked')) {
            _IsItemAssetChecked = "Items";
            $("#DivIssuanceItemList").kendoGrid('destroy').empty();
            LoadGrid();
           
        }
        else {
            _IsItemAssetChecked = "Assets";
            $("#PendingOrdergrid").kendoGrid('destroy').empty();
            LoadGridReceived();
           
        }

    });
})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}

function LoadGrid(SearchID_) {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllOrderPritableList',
                data: {
                    SearchID: SearchID_
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PendingOrdergrid .k-grid-content table tr').length == 0)
                        $('#PendingOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        //pageSize: 15
    });
    $("#PendingOrdergrid").kendoGrid({
        dataSource: dataSource,
/*        height: 600,*/
        sortable: true,
        pageable: false,
        //page: OnPagingSorting,
        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },
        detailTemplate: kendo.template($("#PendingOrderTemplete").html()),
        detailInit: PendingDetailInit,
        detailExpand: function (e) {
            lastRowIndex = $(e.masterRow).index(".k-master-row");
            localStorage.setItem('ExpendRow', lastRowIndex)
        },
        dataBound: function () {
            //this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                //If expand Row exists then it will expanded
                this.expandRow(row);
            }
            else {
      
                //None of the Parent Grid row is expanded then,default First row is expanded
                this.expandRow(this.tbody.find("tr.k-master-row").first());
      
            }
        
        },
        columns: [
            {
                field: "PurchaseOrderMasterID",
                hidden: true
            },
            {
                field: "OrderType",
                hidden: true
            },
            
            {
                field: "RequestNumber",
                title: PORequestNo,
                width: "150px",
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
                field: "Name",
                title: PORequestBy,
                width: "150px",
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
                  field: "Department",
                  title: DeptTitle,
                  width: "150px",
                  template: "# if (Department == null) { #" +
                            "<span >N/A</span>" +
                            "# } else { #" +
                            "<span> #: Department#</span>" +
                            "# } #",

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
                field: "SectionName",
                title: SectionName,
                width: "120px",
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
                field: "SupplierName",
                title: supplierName,
                width: "150px",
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
                field: "CreatedDate",
                title: POOrderDate,
                width: "150px",
                template: "#= kendo.toString(CreatedDate,'dd/MM/yyyy') #",
              
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        template: function (args) {
                            args.element.kendoDatePicker({
                                format: "dd/MM/yyyy"
                            });
                        }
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
                field: "Total",
                title: POTotal,
                width: "150px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operators: {
                            string: {
                                contains: "Contains",
                                eq: "Is equal to",
                                special: "Contains special characters",
                            }
                        },
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            
            },
            
            {
                title: Action,
                command: [
                {
                    template: "<span class='messageicon newmsgicon bg-red printicon' data-receipt = 'PendingOrders'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                }]
            },
        ]
    });
}


function EditSupplier(obj) {
    var Id = $(obj).parent().parent().children().first().next().text();
    $('#_Supplier').parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error')
    $('#AlertUpdateSupplier').modal('show');
    $('#MasterID').val(Id);
}

function PrintOrder(obj) {
    
    var Type= $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
     $.ajax({
        type: "GET",
        url: 'PrintOrder',
        data: { OrderId: Id, Type:Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/OrderPrint/" + data + ".pdf", "_blank");
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function PendingDetailInit(e) {
    
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllOrderPritableDetailList',
                data: function () {
                    return {
                        Id: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PurchaseMastergrid .k-grid-content table tr').length == 0)
                        $('#PurchaseMastergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    detailRow.find(".PendingOrderDetail").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#PendingOrderDetailTemplate").html()),
        dataBound: function () {
            // this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemWiseRemarks) { $('.pointer').eq(y).css("background-color", "#00b300") } })
                //$(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail").data('kendoGrid').hideColumn(2) } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail").data('kendoGrid').hideColumn(4) } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail th[data-title='" + POItemName + "']").eq(y).html(ExpenseHeadTittle); } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail th[data-title='" + ItemWiseDetail + "']").eq(y).html( DetailExpenseHeads ); } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $('.PendingOrderDetail.inner-grid.k-grid.k-widget.k-display-block table').css("width", "1030px") } })
                //If expand Row exists then it will expanded
                this.expandRow(row);
                $(".PendingOrderDetail").find('tr[data-IsDeleted="true"]').find('td').last().hide();
                $(".PendingOrderDetail").find('tr[data-ItemStatus="3"]').find('td').last().hide();
            }
            else {

                //None of the Parent Grid row is expanded then,default First row is expanded
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemWiseRemarks) { $('.pointer').eq(y).css("background-color", "#00b300") } })
               // $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail").data('kendoGrid').hideColumn(2) } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail").data('kendoGrid').hideColumn(4) } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail th[data-title='" + POItemName + "']").eq(y).html(ExpenseHeadTittle); } })
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $(".PendingOrderDetail th[data-title='" + ItemWiseDetail + "']").eq(y).html(DetailExpenseHeads ); } })

                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemOrderType == 'Expense') { $('.PendingOrderDetail.inner-grid.k-grid.k-widget.k-display-block table').css("width", "1030px") } })
                this.expandRow(this.tbody.find("tr.k-master-row").first());
                $(".PendingOrderDetail").find('tr[data-IsDeleted="true"]').find('td').last().hide();
                $(".PendingOrderDetail").find('tr[data-ItemStatus="3"]').find('td').last().hide();
            }
        },

        resizable: true,
        columns: [
         
          {
              field: "Name",
              title: POItemName,
              width: 150
          },
          
            {
                field: "UnitMeasures",
                title: UnitMeasure,
                width: 80
            },
            {
                field: "ItemWiseComment",
                title: ItemWiseDetail,
                width: 120
            },
            {
                field: "UnitQuantity",
                title: UnitQuantity,
                width: 70
            },
            {
                field: "ApprovedQuantity",
                title: POQuantity,
                width: 90
            },                                         
            {
                field: "Rate",
                title: PORate,
                width: 80
            },
            {
                field: "ItemTotal",
                title: TotalRate,
                width: 70
            },            
           
        ],

    });
}

function ConfirmOrderStatus(obj) {

    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    var Status = $(obj).attr('data-status');
    if (Status == 'Approve')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderStatusMsg);
    else if (Status == 'PendingOrder')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(ConfirmPendingOrderListMsg);
    else if (Status == 'Delete')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(PODeleteOrder);
    else
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderRejectMsg);
    
    //$('#CustomAlertOrderDelete').find('#divAlertMessage').html(POStatusConfirmMsg);
    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "UpdateMasterStatus('" + Id + "','" + Status + "')")
    $('#CustomAlertOrderDelete').modal('show');
    //  }
}

function UpdateMasterStatus(Id, Status) {
    
    $.ajax({
        type: "POST",
        url: 'OrderStatusUpdate',
        data: { Id: Id, Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Approve') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Reject') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'PendingOrder') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Delete') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')");
                $('#CustomOrderAlert').modal('show');
            }
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
           
          
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function CheckholidaySortingPaging() {
    var grid = $("#PurchaseMastergrid").data("kendoGrid");

    var options = localStorage["kendo PurchaseOrdergrid-options"];
    if (options) {
        grid.setOptions(JSON.parse(options));
    }
}

function OnPagingSorting(arg) {
    //if ($("#_gridSTEHoliday").dataSource.page())
    //console.log("Paging to page index:" + arg.page);
    setTimeout(function () {
        var grid = $("#PurchaseMastergrid").data("kendoGrid");
        var gridOptions = grid.getOptions();
        var dataSource_ = new kendo.data.DataSource({
            data: dataSource
        });
        gridOptions.dataSource.data = dataSource_;
        gridOptions = grid.getOptions();
   
        localStorage["kendo PurchaseOrdergrid-options"] = kendo.stringify(gridOptions);
    });
}


function GetLastExpenseOrderNum(obj) {
    $('#ExpenseModal').modal('show');
    var ID = $(obj).attr('data-IdperItem');
    var _ItemOrderType = $(obj).attr('data-status');
    $.ajax({
        type: "GET",
        url: 'GetTopThreePOorderDetails',
        data: {
            Id: ID,
            ItemOrderType: _ItemOrderType
        },
        success: function (data) {
            $('#ExpenseName').val(data[0].ItemName);
            $('#ExpenseName').parent().addClass('input--filled');

            $("#ExpenseViewdetailgrid").kendoGrid({
                dataSource: data,
                height: 150,
                sortable: true,
                pageable: false,
                dataBound: function () {
                    $('#ExpenseViewdetailgrid').data('kendoGrid').wrapper.children(".k-grid-pager").find(".k-header").addClass("searchdropdown width35");
                },
                noRecords: {
                    template: "<b>No Record Found</b>"
                },
                rowTemplate: kendo.template($("#ExpenseOrderviewTemplate").html()),
                columns: [
                {
                    field: "MergeOrderID",
                    title: LastOrderno,
                    width: 110,
                },
                {
                    field: "ModifiedDate",
                    title: POOrderDate,
                    width: 110,
                },
                {
                    field: "Department",
                    title: DeptTitle,
                    width: 110,
                },
                {
                    field: "SectionName",
                    title: SectionName,
                    width: 110,
                },
                {
                    field: "RequestName",
                    title: PORequestBy,
                    width: 110,
                },
                {
                    field: "RecievedQuantity",
                    title: ItemReceivedQuantity,
                    width: 110,
                },
                {
                    field: "Rate",
                    title: PORate,
                    width: 110,
                },
                ],
            });
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function Onclick(obj)
{
    var _ItemOrderType = $(obj).attr('data-status');
    if (_ItemOrderType == 'Expense') {
        GetLastExpenseOrderNum(obj)
    }
    else
    {
        GetLastPoOrderNum(obj)
    }

}

function GetEventNameList(obj) {
    SearchID = $('#_OrderList').val();
    EventName = $(obj).val();
    if (EventName != "") {
        $("#PendingOrdergrid").kendoGrid('destroy').empty();
        LoadGrid(SearchID,EventName);
        var grid = $("#PendingOrdergrid").data("kendoGrid");
        grid.bind("detailExpand", grid_detailExpand);
        grid.hideColumn(0);
        //grid.hideColumn(8);
    } else {
        location.reload();
    }

}

function EventPendingOrderprint() {
    SetPrintOrderToTheSelectedRecords();
    var _EventSelection = JSON.stringify(Selection);
    var _EventSortOrder = JSON.parse(_EventSelection);
    var _EventSortOrderLength = _EventSortOrder.filter(x => x.sortOrder != "")
    if (_EventSortOrderLength.length == _EventSortOrder.length) {
        //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
        $.ajax({
            type: "GET",
            url: 'PrintOrderEventSelect',
            data: { EventSelection: _EventSelection },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                window.open("/Files/OrderPrint/" + data + ".pdf", "_blank");
            },
            complete: function () {
                _flagFormChanged = false;
                HidePreLoader();

            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
    }
    else {
        $('#CustomOrderAlert').find('#divAlertMessage').html('Please Select Order Number');
        $('#CustomOrderAlert').find('#btnOk').attr("onclick", " location.reload()")
        $('#CustomOrderAlert').modal('show');
    }

}


//function LoadGridReceived() {
//    dataSource = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllReceivedOrderList',
//                contentType: 'application/json; charset=utf-8',
//                dataType: 'json',
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                complete: function () {
//                    HidePreLoader();
//                    //EntireRowClickable();

//                    if ($('#ReceivedOrdergrid .k-grid-content table tr').length == 0)
//                        $('#ReceivedOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
//                },
//                cache: false
//            }
//        },
//        schema: {
//            data: function (resst) {
//                return resst;
//            },
//            total: function (resst) {
//                return resst.length; // total number of items
//            },
//            model: {
//                fields: {
//                    CreatedDate: { type: "date" }
//                }
//            }
//        },
//        serverFiltering: false,
//        pageSize: 15
//    });
//    $("#ReceivedOrdergrid").kendoGrid({
//        dataSource: dataSource,
//        //height: 600,
//        sortable: true,
//        pageable: true,
//        page: OnPagingSorting,
//        filterable: {
//            mode: "row"
//        },
//        pageable: {

//            messages: {
//                empty: ""
//            }
//        },

//        detailTemplate: kendo.template($("#template").html()),
//        detailInit: detailInit,
//        dataBound: function () {
//            this.expandRow(this.tbody.find("tr.k-master-row").first());
//        },
//        columns: [

//            {
//                field: "InvoiceNumber",
//                title: InvoiceNumber,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }
//            },
//            {
//                field: "CreatedDate",
//                title: InvoiceDate,
//                template: "#= kendo.toString(CreatedDate,'dd/MM/yyyy') #",

//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        template: function (args) {
//                            args.element.kendoDatePicker({
//                                format: "dd/MM/yyyy"
//                            });
//                        }
//                    },
//                    template: function (e) {
//                        e.element.addClass("k-textbox")
//                    },
//                    operators: {
//                        string: {
//                            eq: "Equal to",

//                        }
//                    }
//                }

//            },
//            {
//                field: "Supplier",
//                title: SupplierTitle,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "GrandTotal",
//                title: POTotal,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },

//            {
//                title: Action,
//                width: '211px',
//                command: [{
//                    template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'Received'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
//                }
//                    //{
//                    //    template: "<span class='messageicon newmsgicon bg-red reejectiicon' data-status = 'Reject'  title='" + POReject + "'  onclick='UpdateMasterStatus(this)'><img src='../../images/reject.png'></span>"
//                    //}
//                ]
//            },

//        ]
//    });
//}

//function detailInit(e) {
//    var detailRow = e.detailRow;
//    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
//    dataSource1 = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllReceivedItemListInvNum',
//                data: function () {
//                    return {
//                        Id: ID
//                    };
//                },
//                contentType: 'application/json; charset=utf-8',
//                dataType: 'json',
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                complete: function () {
//                    HidePreLoader();

//                },
//                cache: false
//            }
//        },
//        schema: {
//            data: function (resst) {
//                return resst;
//            },
//            total: function (resst) {
//                return resst.length; // total number of items
//            },
//            model: {
//                fields: {
//                    ModifiedDate: { type: "date" }
//                }
//            }
//        },
//        serverFiltering: false,
//        pageSize: 15
//    });
//    detailRow.find(".orders").kendoGrid({
//        dataSource: dataSource1,
//        //height: 600,
//        sortable: true,
//        pageable: true,
//        page: OnPagingSorting,
//        filterable: {
//            mode: "row"
//        },
//        pageable: {

//            messages: {
//                empty: ""
//            }
//        },

//        detailTemplate: kendo.template($("#template1").html()),
//        detailInit: PurchaseDetailInit,
//        dataBound: function () {
//            this.expandRow(this.tbody.find("tr.k-master-row").first());
//        },

//        columns: [

//            {
//                field: "OrderType",
//                hidden: true
//            },
//            {
//                field: "MergeOrderID",
//                title: RequestPurchaseNo,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }
//            },
//            {
//                field: "RequestNumber",
//                title: POOrderNo,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }
//            },
//            {
//                field: "ModifiedDate",
//                title: POReceivedDate,
//                template: "#= kendo.toString(ModifiedDate,'dd/MM/yyyy') #",

//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        template: function (args) {
//                            args.element.kendoDatePicker({
//                                format: "dd/MM/yyyy"
//                            });
//                        }
//                    },
//                    template: function (e) {
//                        e.element.addClass("k-textbox")
//                    },
//                    operators: {
//                        string: {
//                            eq: "Equal to",

//                        }
//                    }
//                }

//            },
//            {
//                field: "RequestBy",
//                title: PORequestedBy,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "DepartmentName",
//                title: DeptTitle,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "SectionName",
//                title: SectinName,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "Total",
//                title: OrderTotal,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "Fare",
//                title: Fare,
//                hidden: true,
//                width: "80Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "Labor",
//                title: Labor,
//                hidden: true,
//                width: "80Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "Commission",
//                title: Commission,
//                hidden: true,
//                width: "80Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "Miscellaneous",
//                title: Misc,
//                hidden: true,
//                width: "80Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "TotalDiscount",
//                title: TotalDiscount,
//                hidden: true,
//                width: "40Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "AdvPaymentAmount",
//                title: TotalDiscount,
//                hidden: true,
//                width: "40Px",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "GrandTotal",
//                title: POTotal,

//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "ShortDescription",
//                title: Ordershortdescription,

//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
           

//        ]
//    });
//}

//function PurchaseDetailInit(e) {
//    var detailRow = e.detailRow;
//    var ID = e.masterRow[0].firstElementChild.nextElementSibling.nextElementSibling.textContent
//    dataSource1 = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllReceivedItemList',
//                data: function () {
//                    return {
//                        Id: ID
//                    };
//                },
//                contentType: 'application/json; charset=utf-8',
//                dataType: 'json',
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                complete: function () {
//                    HidePreLoader();
//                    //EntireRowClickable();

//                },
//                cache: false
//            }
//        },
//        serverFiltering: false,
//        pageSize: 15
//    });
//    detailRow.find(".orders1").kendoGrid({
//        dataSource: dataSource1,
//        scrollable: false,
//        sortable: true,
//        pageable: true,
//        rowTemplate: kendo.template($("#ReceivedItemTemplate").html()),

//        columns: [
//            {
//                field: "Name",
//                title: POItemName
//            },
//            {
//                field: "ItemWiseComment",
//                title: ItemWiseDetail

//            },
//            {
//                field: "RequestQuantity",
//                title: POApproveQuantity
//            },
//            {
//                field: "ApprovedQuantity",
//                title: POReceiveQuantity
//            },
//            //{
//            //    field: "OldPrice",
//            //    title: POOLRate
//            //},
//            {
//                field: "Rate",
//                title: PORate
//            },
//            {
//                field: "ItemTotal",
//                title: POTotal
//                //title: POReceivedItemTotal
//            },

           


//        ],

//    });
//}

function GetOrderTypesList(obj) {
    var ID = $(obj).val();
   
    LoadGrid(ID)
    var grid = $("#PendingOrdergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    LoadGrid(ID)
}

