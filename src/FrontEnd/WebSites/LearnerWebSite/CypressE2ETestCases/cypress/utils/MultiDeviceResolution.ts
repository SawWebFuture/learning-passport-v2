export const prepareTestsForDevices = (callback: any) => {
    const device_model =  Cypress.env('Device_Model') ??  Cypress.env('Default_Device_Model');
    const device_width = Cypress.env('Device_Width') ?? Cypress.env('Default_Device_Width');
    const device_height = Cypress.env('Device_Height') ?? Cypress.env('Default_Device_Height');
    
    const browser = Cypress.env('Browser');
    const role = Cypress.env('Role');
    context(`Role: ${role} | Browser: ${browser} | Device: ${device_model} (${device_width} X ${device_height}) | `, () => {
        var text = "Role: "+role+" | Browser: "+browser+" | Device: "+device_model+" ("+device_width+" X " +device_height+") |"; 
        beforeEach(() => {
            cy.viewport(parseInt(device_width), parseInt(device_height));
        });
        callback();
    });
}