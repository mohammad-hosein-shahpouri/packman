import { Fragment } from "react/jsx-runtime";
import { Link, useParams } from "react-router-dom";
import { useState, useLayoutEffect, useMemo } from "react";
import type { FileTree, GetArtifactTreeResponse } from "../../utils/api";
import { GetAsync } from "../../utils/httpClient";
import { FileTreeIcon } from "../../components";
import { faFolderOpen } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

export default function BrowseArtifactsPage() {
    const { repositoryName, "*": root } = useParams();

    const pathParts = useMemo(() => root ? root.split('/') : [], [root])
    const [fileTree, setFileTree] = useState<FileTree[]>();
    useLayoutEffect(() => {
        const data = {
            repositoryName: repositoryName,
            root: root
        }

        GetAsync<GetArtifactTreeResponse>(`/api/Repositories/${repositoryName}/artifacts/tree`, {
            body: data
        }).then(({ ok, data }) => {
            if (ok && data) {
                let tree: FileTree = data.files!
                for (let i = 0; i < pathParts.length; i++)
                    tree = tree.nodes![0]

                setFileTree(tree.nodes)
            }
        })
    }, [repositoryName, root, pathParts])

    const parentDirectoryUrl = useMemo(() => {

        let path = `/browse/repository/`
        if (pathParts.length === 0)
            return path;

        path += `/${repositoryName}`
        for (const part of pathParts.slice(0, -1))
            path += `/${part}`

        return path;

    }, [repositoryName, pathParts])

    return (<Fragment>
        <table className="relative inline-flex flex-col p-3">
            <thead>
                <tr className="flex grow flex-row gap-2 justify-between w-full">
                    <th>name</th>
                </tr>
            </thead>
            <tbody>
                <tr className="flex grow flex-row gap-2 justify-between w-full">
                    <Link to={parentDirectoryUrl}>
                        <td>
                            <FontAwesomeIcon icon={faFolderOpen} className="text-primary" />
                        </td>
                        <td>
                            Parent Directory
                        </td>
                    </Link>
                </tr>
                {
                    (fileTree ?? [])
                        .sort((a, b) => Number(b.isDirectory) - Number(a.isDirectory))
                        .map(({ name, isDirectory }, index) =>
                            <tr key={index} className="flex grow flex-row gap-2 justify-between w-full">

                                {
                                    isDirectory ? (<Link to={`/browse/repository/${repositoryName}/${root}/${name}`}>
                                        <td>
                                            <FileTreeIcon isDirectory={isDirectory!} name={name!} />
                                        </td>
                                        <td>
                                            {name}
                                        </td>
                                    </Link>) : (<a href={`/-/${repositoryName}/${root}/${name}`}>
                                        <td>
                                            <FileTreeIcon isDirectory={isDirectory!} name={name!} />
                                        </td>
                                        <td>
                                            {name}
                                        </td>
                                    </a>)

                                }


                            </tr>
                        )
                }
            </tbody>
        </table>
    </Fragment>)
}