var dataSource1;
var lastRowIndex;
var dataSource;
var Link = "";
$(document).ready(function () {
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    // localStorage.clear();
    LoadGrid();
    //var grid = $("#AssetRepairOrdergrid").data("kendoGrid");
    //grid.bind("detailExpand", grid_detailExpand);
    //grid.hideColumn(0);
    //CheckholidaySortingPaging();
    $('#UpateQuanity, #UnitPrice ,#TotalAmountSpent').on('keypress', function (event) {
        return (((event.which > 47) && (event.which < 58)) || (event.which == 13));
    });
    $("#ReceiverBy ,#_Supplier ,#JamiaReceiverBy").kendoDropDownList({
        filter: "contains",
    });
    $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date(),
        disableDates: function (date) {
            var Prevdate = new Date();
            Prevdate.setDate(Prevdate.getDate() - 1);

            if (date < Prevdate) {
                return true;
            } else {
                return false;
            }
        },
        Culture: ("en-US") //Set culture,

    });
    
})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}
function LoadGrid() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAssetRepairOrderList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#AssetRepairOrdergrid .k-grid-content table tr').length == 0)
                        $('#AssetRepairOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    ModifiedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    $("#AssetRepairOrdergrid").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: true,
        page: OnPagingSorting,
        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },
        detailTemplate: kendo.template($("#AssetRepairOrderTemplate").html()),
        detailInit: PurchaseDetailInit,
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
                $("#AssetRepairOrdergrid tr td:contains('false')").each(function () {
                    $(this).parent().find('.approveicon').hide()
                });
            }
            else {

                //None of the Parent Grid row is expanded then,default First row is expanded
                this.expandRow(this.tbody.find("tr.k-master-row").first());
                $("#AssetRepairOrdergrid tr td:contains('false')").each(function () {
                    $(this).parent().find('.approveicon').hide()
                });
            }

        },
        columns: [
             //{
             //    field: "PurchaseOrderMasterID",
             //},
             {
                 field: "MergeOrderID",
                 title: POOrderNo,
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
                 field: "RequestBy",
                 title: PORequestBy,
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
                   field: "Supplier",
                   title: SupplierTitle,
                   template: "# if (Supplier == null) { #" +
                             "<span >N/A</span>" +
                             "# } else { #" +
                             "<span> #: Supplier#</span>" +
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
                 field: "Total",
                 title: POTotal,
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
                 field: "ModifiedDate",
                 title: POOrderDate,
                 template: "#= kendo.toString(ModifiedDate,'dd/MM/yyyy') #",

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
                field: "ISAssetRepairReturn",
                hidden: true
            },
             {
                 title: Action,
                 command: [{
                     template: "<span class='messageicon newmsgicon' style='display:" + ViewMode + "' title='" + Edit + "'  onclick='EditSupplier(this)'><img src='../../images/edit-icon.svg'></span>"
                 }, {
                     template: " <span class='newmsgicon approveicon' style='display:" + ViewMode + "' data-status = 'AssetRepairDetail' title='" + POGenerate + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/tick-symbol.svg'></span>"
                 }, {
                 //    template: "<span class='messageicon newmsgicon bg-red reejectiicon' data-status = 'Reject'  title='" + POReject + "'  onclick='ConfirmOrderStatus(this)'><img src='../../images/reject.png'></span>"
                 //}, {
                     template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'AssetRepairDetail'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                 }]
             },
        ]
    });
}

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    // window.open('/PurchaseOrder/PrintOrder?OrderId='+Id +'&Type='+Type);
    $.ajax({
        type: "GET",
        url: '/PurchaseOrder/PrintOrder',
        data: { OrderId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/OrderPrint/" + data + ".pdf", "_blank")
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
function PurchaseDetailInit(e) {
    var detailRow = e.detailRow;
    var MergeID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAssetRepairDetailList',
                data: function () {
                    return {
                        MergeId: MergeID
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
    detailRow.find(".AssetRepairDetailgrid").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#AssetRepairDetailTemplate").html()),

        columns: [
             {
                 field: "RequestQuantity",
                 title: POQuantity
             },
              {
                  field: "ApprovedQuantity",
                  title: POApproveQuantity
              },
             {
                 field: "Name",
                 title: POItemName
             },
             {
                 field: "UnitMeasures",
                 title: UnitMeasure
             },
             {
                field: "ItemWiseComment",
                title: ItemWiseDetail
               
            },
             {
                 field: "Rate",
                 title: PORate
             },

             //{
             //    title: Action,

             //}
        ],

    });
}

function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val(obj.parentElement.parentElement.childNodes[5].textContent)
    $('#ItemId').val($(obj).attr('data-ItemId'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#UnitID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
}
function UpdateOrder() {
    
    var ItemId = $('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#UnitID').val();
    if ($('#UnitPrice').val() != "" || $('#UpateQuanity').val() != "") {
        $.ajax({
            type: "POST",
            url: 'UpdateOrder',
            data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {

                if (data.Item) {
                    $('#UpdateQuantity').modal('hide');
                    $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "$('#CustomAssetRepairAlert').modal('hide')")
                    $('#CustomAssetRepairAlert').modal('show');
                }

            },
            complete: function () {
                _flagFormChanged = false;
                HidePreLoader();
                // location.reload();
                if (localStorage["kendo PurchaseOrdergrid-options"] != null) {
                    CheckholidaySortingPaging();
                    GetDataSource();
                }
                else {
                    location.reload();
                }


            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
    }

}

function GetDataSource() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPurchaseMasterOrderList',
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
        pageSize: 15
    });
}

function ConfirmOrderStatus(obj) {
    var Order = {
        Id: obj.parentElement.parentElement.firstChild.nextElementSibling.textContent,
        Status: $(obj).attr('data-status')
    }
    if (Order.Status == 'AssetRepairDetail')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(AssetRepairDetailsConfirmMsg);

    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "UpdateMasterStatus('" + Order.Id + "','" + Order.Status + "')")
    $('#ConfirmAlertOrder').modal('show');
}
function UpdateMasterStatus(Id, Status) {
    //var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //var Status = $(obj).attr('data-status');
    $.ajax({
        type: "POST",
        url: 'OrderStatusUpdate',
        data: { Id: Id, Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'AssetRepairDetail') {
                $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomAssetRepairAlert').modal('show');
            }
            else {
                $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", " $('#CustomAssetRepairAlert').modal('hide')")
                $('#CustomAssetRepairAlert').modal('show');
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

function ConfirmUpdateItem(obj) {
    
    var Item = {
        ID: $(obj).attr('data-itemid'),
        Status: $(obj).attr('data-status'),
        ItemId: $(obj).attr('data-IdperItem'),
        ActionId: $(obj).attr('id'),
        OrderId: $(obj).attr('data-OrderID')
    }

    if (Item.Status == 'Received')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POReceivedOrderItemMsg);
    else
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderItemPendingMsg);




    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "UpdateItemStatus('" + Item.ID + "','" + Item.Status + "','" + Item.ItemId + "','" + Item.ActionId + "','" + Item.OrderId + "')")
    $('#ConfirmAlertOrder').modal('show');
}
function UpdateItemStatus(Id, Status, ItemId, ActionId, OrderId) {
    $("span#" + ActionId + "[data-itemid='" + Id + "']").hide()
    $.ajax({
        type: "POST",
        url: 'ItemStatusUpdate',
        data: { Id: Id, Status: Status, ItemId: ItemId, OrderId: OrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Accepted') {
                $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "$('#CustomAssetRepairAlert').modal('hide')")
                $('#CustomAssetRepairAlert').modal('show');
            }
            else if (data.Item == 'Rejected') {
                $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "$('#CustomAssetRepairAlert').modal('hide')")
                $('#CustomAssetRepairAlert').modal('show');
            }
            else if (data.Item == 'Received') {

                $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "$('#CustomAssetRepairAlert').modal('hide')")
                $('#CustomAssetRepairAlert').modal('show');

            }
            else if (data.Item == 'Pending') {
                if (data.Msg == 'DistoryOrder') {
                    location.reload();
                }
                else {
                    $('#CustomAssetRepairAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "$('#CustomAssetRepairAlert').modal('hide')")
                    $('#CustomAssetRepairAlert').modal('show');
                }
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
function EditSupplier(obj) {
    var Id = $(obj).parent().parent().children().first().next().text();
    $('#ReceiverBy').parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error')
    $('#AlertUpdateAssetRepair').modal('show');
    $('.RequireLable').hide();
    $('#MasterID').val(Id);

    //GetAdvancePaymentReceviedBy(Id);
}
function EditAssetDetail() {
    var _Id = $('#MasterID').val();
    var _Supplier = $('#_Supplier').val();
    var _ReceiverBy = $('#ReceiverBy').val();
    var _JamiaReceiverBy = $('#JamiaReceiverBy').val();
    var _RepairReturnDate = $('#RepairReturnDate').val();
    var _JamiaReceiverDate = $('#JamiaReceiverDate').val();
    var _TotalAmountSpent = $('#TotalAmountSpent').val();
    var _RepairDetails = $('#RepairDetails').val();

    if ($('#ReceiverBy').val() == "") {
        $('#ReceiverBy').parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
    }
    else if ($('#_Supplier').val() == "") {
             $('#_Supplier').parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
    }
    else {
        
        $.ajax({
            type: "POST",
            url: 'UpdateAssetDetails',
            data: { Id: _Id, Supplier: _Supplier, ReceiverBy: _ReceiverBy, JamiaReceiverBy:_JamiaReceiverBy, RepairReturnDate: _RepairReturnDate, JamiaReceiverDate: _JamiaReceiverDate, TotalAmountSpent: _TotalAmountSpent, RepairDetails: _RepairDetails },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data == true) {
                    $('#AlertUpdateAssetRepair').modal('hide');
                    $('#CustomAssetRepairAlert').find('#divAlertMessage').html(AssetRepairUpdatedMasg);
                    $('#CustomAssetRepairAlert').find('#btnOk').attr("onclick", "location.reload()")
                    $('#CustomAssetRepairAlert').modal('show');
                    $('#TotalAmountSpent').val('0');
                    $('#RepairDetails').val('');
                    $('#_Supplier').val('').data("kendoDropDownList").text("---Select---");
                    $('#ReceiverBy').val('').data("kendoDropDownList").text("---Select---");
                    $('#JamiaReceiverBy').val('').data("kendoDropDownList").text("---Select---");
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
}


//function GetAdvancePaymentReceviedBy(obj) {
//    if (obj != "") {
//        $.ajax({
//            type: "GET",
//            url: "GetAdvancePaymentAndRemarks",
//            data: { MergeOrderID: obj },
//            dataType: "json",
//            success: function (fresponse) {
//                $('#_ReceiverPerson').data("kendoDropDownList").text(fresponse.EmployeeName);
//                $('#_ReceiverPerson').parent().addClass('input--filled');
               
//                $('#AdvanceAmount').val(fresponse.AdvPaymentAmount);
//                $('#AdvanceAmount').parent().addClass('input--filled');

//                $('#Remarks').val(fresponse.Explanation);
//                $('#Remarks').parent().addClass('input--filled');
               
//            },
//            failure: function (response) {
//                alert(response.responseText);
//            },
//            error: function (response) {
//                alert(response.responseText);
//            }
//        });
//    }
//}

