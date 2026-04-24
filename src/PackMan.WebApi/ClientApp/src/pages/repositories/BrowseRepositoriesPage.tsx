import { faXmarkCircle, faCheckCircle, faFolder } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Fragment, useLayoutEffect, useState } from "react";
import { Link } from "react-router-dom";
import type { GetRepositoryListResponse } from "utils/api";
import { GetAsync } from "utils/httpClient";

export default function BrowseRepositoriesPage() {

    const [repositories, setRepositories] = useState<GetRepositoryListResponse[]>([]);
    useLayoutEffect(() => {
        GetAsync<GetRepositoryListResponse[]>("/api/Repositories", {
            //headers: {
            //    "":""
            //}
        }).then(({ ok, data }) => {
            if (ok && data) {
                setRepositories(data)
            }
        })
    }, [])

    return (<Fragment>
        <table className="relative inline-flex flex-col p-3">
            <thead>
                <tr className="flex grow flex-row gap-2 justify-between w-full">
                    <th>name</th>
                    <th>public</th>
                </tr>
            </thead>
            <tbody>
                {
                    repositories.map(({ name, isPublic }, index) =>
                        <tr key={index} className="flex grow flex-row gap-2 justify-between w-full">
                            <Link to={`/browse/repository/${name}/`}>
                                <FontAwesomeIcon icon={faFolder} className="text-primary" />
                                {name}
                            </Link>
                            <td>
                                {
                                    isPublic ?
                                        <FontAwesomeIcon icon={faCheckCircle} className="text-success" />
                                        :
                                        <FontAwesomeIcon icon={faXmarkCircle} className="text-danger" />
                                }
                            </td>
                        </tr>
                    )
                }
            </tbody>
        </table>
    </Fragment>)
}
