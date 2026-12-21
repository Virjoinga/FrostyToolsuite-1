using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorTeamFilterEntityData")]
	public class PVZPlayerIteratorTeamFilterEntity : PVZPlayerIteratorFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorTeamFilter";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorTeamFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

