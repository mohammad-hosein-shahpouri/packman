import { faFolder, faFileZipper,faFileCode } from "@fortawesome/free-solid-svg-icons";
import { faDebian } from "@fortawesome/free-brands-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Fragment, useCallback } from "react";

type props = {
    isDirectory: boolean
    name: string
}

export function FileTreeIcon({ isDirectory, name }: props) {

    const fileIcon = useCallback(() => {
        if (name.endsWith('.deb'))
            return faDebian;

        if (name.endsWith('.gz') || name.endsWith('.bz2'))
            return faFileZipper;


        if (name.endsWith('.asc') || name.endsWith('gpg'))
            return faFileZipper;

        return faFileCode;
    }, [name])

    if (isDirectory)
        return (<Fragment>
            <FontAwesomeIcon icon={faFolder} className="text-primary" />
        </Fragment>)

    return (<Fragment>
        <FontAwesomeIcon icon={fileIcon()} />
    </Fragment>)
}