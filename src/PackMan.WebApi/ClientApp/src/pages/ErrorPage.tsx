import { Fragment } from 'react'

export default function ErrorPage({ statusCode }: { statusCode: number }) {
    return (<Fragment> {statusCode} </Fragment>)
}