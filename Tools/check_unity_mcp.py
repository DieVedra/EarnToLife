"""Check the local Unity MCP session without editing the project. Run with the MCP server's Python."""
import asyncio
import json
from pathlib import Path

from mcp import ClientSession
from mcp.client.streamable_http import streamable_http_client


async def read(session, resource):
    response = await session.read_resource(f"mcpforunity://{resource}")
    payload = json.loads(response.contents[0].text)
    if not payload.get("success"):
        raise RuntimeError(payload.get("error") or payload.get("message") or resource)
    return payload.get("data", payload)


async def main():
    root = Path(__file__).resolve().parents[1]
    async with streamable_http_client("http://127.0.0.1:8080/mcp") as (rx, tx, _):
        async with ClientSession(rx, tx) as session:
            await session.initialize()
            instances = (await read(session, "instances"))["instances"]
            matches = [item["id"] for item in instances if item["name"] == root.name]
            if len(matches) != 1:
                raise RuntimeError(f"Expected one connected {root.name} editor, found {len(matches)}")
            selected = await session.call_tool("set_active_instance", {"instance": matches[0]})
            if selected.isError:
                raise RuntimeError(selected.content[0].text)
            project = await read(session, "project/info")
            if Path(project["projectRoot"]).resolve() != root:
                raise RuntimeError(f"Unexpected project: {project['projectRoot']}")
            for _ in range(6):
                state = await read(session, "editor/state")
                if state["advice"]["ready_for_tools"]:
                    break
                await asyncio.sleep(0.5)
            tools = {tool.name for tool in (await session.list_tools()).tools}
            required = {"read_console", "manage_prefabs", "manage_scene", "manage_gameobject"}
            print(matches[0], project["unityVersion"], project["projectRoot"], f"({len(tools)} tools)")
            if required - tools:
                raise RuntimeError(f"Unavailable tools: {sorted(required - tools)}")
            if not state["advice"]["ready_for_tools"]:
                if state["advice"]["blocking_reasons"] != ["stale_status"]:
                    raise RuntimeError(f"Editor busy: {state['advice']}")
                print("Warning: stale editor state. Verify readiness before editing.")
            console = await session.call_tool("read_console", {"action": "get", "types": ["error"], "count": 3})
            if console.isError:
                raise RuntimeError(console.content[0].text)
            print("Console:", console.content[0].text[:400] if console.content else "empty")
            print("Unity MCP connected")


if __name__ == "__main__":
    try:
        asyncio.run(asyncio.wait_for(main(), timeout=30))
    except Exception as error:
        while isinstance(error, BaseExceptionGroup) and len(error.exceptions) == 1:
            error = error.exceptions[0]
        raise SystemExit(f"Unity MCP check failed: {error or type(error).__name__}") from None
