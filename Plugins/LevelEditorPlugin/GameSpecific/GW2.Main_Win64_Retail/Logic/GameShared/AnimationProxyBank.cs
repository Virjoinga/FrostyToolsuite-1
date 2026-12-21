using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AnimationProxyBankData")]
	public class AnimationProxyBank : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimationProxyBank";
		public override dynamic Realm => Data.Realm;

		public AnimationProxyBank(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

