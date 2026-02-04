// Función para descargar archivos
window.downloadFile = (filename, content) => {
    const element = document.createElement('a');
    const file = new Blob([content], { type: 'text/plain' });
    element.href = URL.createObjectURL(file);
    element.download = filename;
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
};

// Función para confirmar acciones
window.confirmAction = (message) => {
    return window.confirm(message);
};

// Función para mostrar alertas
window.showAlert = (message) => {
    window.alert(message);
};