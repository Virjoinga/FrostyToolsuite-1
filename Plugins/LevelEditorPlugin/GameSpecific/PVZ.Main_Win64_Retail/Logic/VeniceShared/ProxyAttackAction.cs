using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ProxyAttackActionData")]
	public class ProxyAttackAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ProxyAttackAction";

		public ProxyAttackAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

