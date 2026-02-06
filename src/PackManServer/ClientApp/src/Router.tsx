import { Fragment, lazy, type LazyExoticComponent, type JSX, useMemo } from 'react'
import { Navigate, Route, Routes } from 'react-router-dom'
//import { PageLoader } from 'components/PageLoader'
import _ from 'lodash'

interface RoutePattern {
    path: string
    element: LazyExoticComponent<() => JSX.Element>
}

const routeDefinitions: Record<string, RoutePattern> = {
    "repositories": {
        path: "/browse/repository",
        element: lazy(async () => await import('pages/repositories/BrowseRepositoriesPage'))
    },
    "artifacts": {
        path: "/browse/repository/:repositoryName/*",
        element: lazy(async () => await import('pages/artifacts/BrowseArtifactsPage'))
    }
}

//const ErrorPage = lazy(async () => await import('pages/ErrorPage'))
export function Router() {
    const routes: RoutePattern[] = useMemo(() => _.flatMap(routeDefinitions, f => f), [])

    return (
        <Fragment>
            <Routes>
                {
                    routes.map(({ path, element: Element }, index) =>
                        <Route path={path} element={<Element />} key={index} />
                    )
                }
                <Route path={'/'} element={<Navigate to="/@/browse/repository" />} />
            </Routes>
        </Fragment>
    )
}