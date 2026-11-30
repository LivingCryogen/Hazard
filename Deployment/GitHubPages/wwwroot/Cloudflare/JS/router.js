export function readURLRoute() {
    const hashString = location.hash.slice(1); // remove the hash(#)
    const routeParams = new URLSearchParams(hashString);

    // ROUTING~!!
}