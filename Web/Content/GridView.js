(function() {
    var selectedIds;
    function onGridViewInit(s, e) {
        AddAdjustmentDelegate(adjustGridView);
        updateToolbarButtonsState();
    }
    function onGridViewSelectionChanged(s, e) {
        updateToolbarButtonsState();
    }
    function adjustGridView() {
        gridView.AdjustControl();
    }
    function updateToolbarButtonsState() {
        var enabled = gridView.GetSelectedRowCount() > 0;
        pageToolbar.GetItemByName("Delete").SetEnabled(enabled);
        pageToolbar.GetItemByName("Export").SetEnabled(enabled);

        pageToolbar.GetItemByName("Edit").SetEnabled(gridView.GetFocusedRowIndex() !== -1);
    }
    function onPageToolbarItemClick(s, e) {
        switch(e.item.name) {
            case "ToggleFilterPanel":
                toggleFilterPanel();
                break;
            case "New":
                gridView.AddNewRow();
                break;
            case "aplicarOrden":
                AplicarOrden();
                break;
            case "Edit":
                gridView.StartEditRow(gridView.GetFocusedRowIndex());
                break;
            case "Delete":
                deleteSelectedRecords();
                break;
            case "Export":
                gridView.ExportTo(ASPxClientGridViewExportFormat.Xlsx);
                break;
            case "Buscar":
                mostrarModal();
                break; 
             case "BuscarPaciente":
                mostrarModalPaciente();
                break;  
            case "BuscarPiloto":
                mostrarModalPiloto();
                break;  
            case "CambiarEstado":
                cambiarEstado();
                break;  
            case "configuracion":
                configuracion();
                break;  

        }
    }

    function OnGetRowValues(value) {
        ID_ESTADO.SetValue(value[0]);
        $("#ID_BIEN").val(value[1])
    } 

    function cambiarEstado() {
        //gridView.GetSelectedKeysOnPage(); obtiene todos los ids
        var index = gridView.GetFocusedRowIndex();
        var key = gridView.GetRowKey(index);

        if (key != null) {
            $("#ID_INVENTARIO").val(key)
            gridView.GetRowValues(index, 'ID_ESTADO;ID_BIEN', OnGetRowValues);
            ModalCambiarEstado.Show();
        }
    }

    function sleep(ms) {
      return new Promise(resolve => setTimeout(resolve, ms));
    }

    function OnGetRowValuesEmpleadoHR(value) {
        
        if(value[0]==null || value[0]==false){
            $().toastmessage('showErrorToast', 'Este empleado no esta configurado con horario rotativo');
        }         
        else{
        
            //CARGA DE EVENTOS EN EL CONTROL CALENDARIO
           
            $('#calendar').fullCalendar('destroy');
            ModalConfiguracion.Show();
            $('#calendar').fullCalendar({
                header: {
                    left: 'month,basicWeek,basicDay',
                    center: 'title',
                    right: 'prevYear,nextYear,prev,next today'
                },
                defaultView: 'month',
                locale: "es",
                eventLimit: true,
                events: function (start, end, timezone, callback) {
                  
                        $.ajax({
                            url: "/RRHEmpleado/ObtenerEventos",
                            data: {
                                fechaIni: start.unix(),
                                fechaFin: end.unix(),
                                ID_EMPLEADO: value[1]
                            },
                            success: function (doc) {
                                callback(doc);
                            }
                        });

                },
                eventClick: function (event) {         
                    if(confirm('¿Esta seguro de eliminar el evento ?')) {
                        if (event.url) {
                            var url = event.url.split('?')[0];
                            var id = event.url.split('?')[1];

                            $.ajax({
                                type: "POST",
                                url: url,
                                data: { id: id },
                                success: function (data) {
                                   if(data !="")
                                        $().toastmessage('showErrorToast',data);

                                      $('#calendar').fullCalendar('refetchEvents');
                                },
                                error: function () {
                                    $().toastmessage('showErrorToast', 'Fallo al eliminar el evento');
                                }
                            });
               
                          }
                       }
                        return false;
                    }            
            });
         }
    } 

   function  configuracion(){
        var index = gridView.GetFocusedRowIndex();
        var key = gridView.GetRowKey(index);

        gridView.GetRowValues(index, 'RRHH_HORARIO_ROTATIVO;ID', OnGetRowValuesEmpleadoHR);

           
    }

   function mostrarModalPiloto(){
       ModalBuscarPiloto.Show();
    }

   function mostrarModalPaciente(){
       ModalBuscarPaciente.Show();
    }

    function mostrarModal() {
        ModalBuscar.Show();
    }
    function AplicarOrden() {
        ModalAplicarOrden.Show();
    }
    function deleteSelectedRecords() {
        if(confirm('¿Esta seguro de eliminar los registros?')) {
            gridView.GetSelectedFieldValues("ID", getSelectedFieldValuesCallback);
        }
    }
    function onFiltersNavBarItemClick(s, e) {
        var filters = {
            All: "",
            Active: "[Status] = 1",
            Bugs: "[Kind] = 1",
            Suggestions: "[Kind] = 2",
            HighPriority: "[Priority] = 1"
        };
        gridView.ApplyFilter(filters[e.item.name]);
        HideLeftPanelIfRequired();
    }

    function toggleFilterPanel() {
        filterPanel.Toggle();
    }

    function onFilterPanelExpanded(s, e) {
        adjustPageControls();
        searchButtonEdit.SetFocus();
    }

    function onGridViewBeginCallback(s, e) {
        e.customArgs['SelectedRows'] = selectedIds;
    }
    function getSelectedFieldValuesCallback(values) {
        selectedIds = values.join(',');
        gridView.PerformCallback({ customAction: 'delete' });
    }

    window.onGridViewBeginCallback = onGridViewBeginCallback;
    window.onGridViewInit = onGridViewInit;
    window.onGridViewSelectionChanged = onGridViewSelectionChanged;
    window.onPageToolbarItemClick = onPageToolbarItemClick;
    window.onFilterPanelExpanded = onFilterPanelExpanded;
    window.onFiltersNavBarItemClick = onFiltersNavBarItemClick;
})();