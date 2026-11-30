// DOM Utilities

// Clone a template by ID and return
export function cloneTemplate(id) {
    return document.getElementById(id).content.cloneNode(true);
}

export function fill(container, fieldValues) {
    for (const [field, value] of Object.entries(fieldValues)) {
        const element = container.querySelector(`[data-field="${field}"]`);
        element?.replaceChildren(value ?? "");
    }
}